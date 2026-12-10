using MaintenanceSystem.Application.Modules.Equipments.DTOs;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Entities.Equipments;
using MaintenanceSystem.Domain.Rules;
using MaintenanceSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Crud.Services
{
    internal sealed class EquipmentService(ProjectDbContext db)
        : CrudService<Equipment, EquipmentDTO, SaveEquipmentRequest>(db)
    {
        protected override string EntityLabel => "El equipo";

        protected override string InUseMessage =>
            "El equipo tiene mantenimientos registrados y no se puede eliminar; desactívelo en su lugar.";

        protected override IQueryable<Equipment> ReadQuery =>
            Db.Equipments
                .Include(x => x.Plant)
                .Include(x => x.EquipmentType);

        protected override IQueryable<Equipment> Sort(IQueryable<Equipment> query) =>
            query.OrderBy(x => x.Plant.Code).ThenBy(x => x.Code);

        protected override EquipmentDTO ToDto(Equipment x) => new()
        {
            Id = x.Id,
            PlantId = x.PlantId,
            PlantCode = x.Plant.Code,
            EquipmentTypeId = x.EquipmentTypeId,
            EquipmentTypeName = x.EquipmentType.Name,
            Code = x.Code,
            Name = x.Name,
            Location = x.Location,
            Level = x.Level,
            FrequencyMonths = x.FrequencyMonths,
            LastDoneDate = x.LastDoneDate,
            NextDueMonth = x.NextDueMonth,
            IsActive = x.IsActive
        };

        protected override void Normalize(SaveEquipmentRequest r)
        {
            r.Code = Check.Code(r.Code);
            r.Name = Check.Clean(r.Name);
            r.Location = Check.Clean(r.Location);
        }

        protected override async Task ValidateAsync(SaveEquipmentRequest r, Equipment? current, List<string> errors, CancellationToken ct)
        {
            Check.Text(errors, r.Code, "El código", 50, true);
            Check.Text(errors, r.Name, "El nombre", 150, true);
            Check.Text(errors, r.Location, "La ubicación", 150);

            await ValidatePlantAsync(r, errors, ct);
            await InheritFromTypeAsync(r, errors, ct);
            ResolveNextDueMonth(r);
            await ValidateUniqueCodeAsync(r, current, errors, ct);
        }

        protected override void Apply(SaveEquipmentRequest r, Equipment e)
        {
            e.PlantId = r.PlantId;
            e.EquipmentTypeId = r.EquipmentTypeId;
            e.Code = r.Code!;
            e.Name = r.Name!;
            e.Location = r.Location;
            e.Level = r.Level!.Value;
            e.FrequencyMonths = r.FrequencyMonths!.Value;
            e.LastDoneDate = r.LastDoneDate;
            e.NextDueMonth = r.NextDueMonth!.Value;
            e.IsActive = r.IsActive;
        }

        private async Task ValidatePlantAsync(SaveEquipmentRequest r, List<string> errors, CancellationToken ct)
        {
            if (!await Db.Plants.AnyAsync(x => x.Id == r.PlantId, ct))
                errors.Add("La planta es obligatoria.");
        }

        /// <summary>
        /// Level and frequency are inherited from the type when they are not captured.
        /// </summary>
        private async Task InheritFromTypeAsync(SaveEquipmentRequest r, List<string> errors, CancellationToken ct)
        {
            EquipmentType? type = await Db.EquipmentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.EquipmentTypeId, ct);
            if (type is null)
            {
                errors.Add("El tipo de equipo es obligatorio.");
                return;
            }

            r.Level ??= type.DefaultLevel;
            r.FrequencyMonths ??= type.DefaultFrequencyMonths;
            Check.Defined(errors, r.Level, "El nivel");
            Check.Defined(errors, r.FrequencyMonths, "La frecuencia");
        }

        private static void ResolveNextDueMonth(SaveEquipmentRequest r)
        {
            if (r.NextDueMonth is not null)
            {
                r.NextDueMonth = MaintenanceSchedule.FirstOfMonth(r.NextDueMonth.Value);
                return;
            }

            if (r.FrequencyMonths is not null)
                r.NextDueMonth = MaintenanceSchedule.NextDueMonth(r.LastDoneDate, r.FrequencyMonths.Value);
        }

        private async Task ValidateUniqueCodeAsync(SaveEquipmentRequest r, Equipment? current, List<string> errors, CancellationToken ct)
        {
            var id = current?.Id ?? 0;
            if (r.Code is not null && await Db.Equipments.AnyAsync(x => x.Code == r.Code && x.Id != id, ct))
                errors.Add($"Ya existe un equipo con el código '{r.Code}'.");
        }
    }
}
