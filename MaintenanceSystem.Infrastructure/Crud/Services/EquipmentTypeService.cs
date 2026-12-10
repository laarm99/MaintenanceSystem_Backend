using MaintenanceSystem.Application.Modules.Catalogs.DTOs;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Crud.Services
{
    internal sealed class EquipmentTypeService(ProjectDbContext db)
        : CrudService<EquipmentType, EquipmentTypeDTO, SaveEquipmentTypeRequest>(db)
    {
        protected override string EntityLabel => "El tipo de equipo";

        protected override IQueryable<EquipmentType> Sort(IQueryable<EquipmentType> query) => query.OrderBy(x => x.Name);

        protected override EquipmentTypeDTO ToDto(EquipmentType x) => new()
        {
            Id = x.Id,
            Name = x.Name,
            DefaultLevel = x.DefaultLevel,
            DefaultFrequencyMonths = x.DefaultFrequencyMonths,
            Instructions = x.Instructions,
            IsActive = x.IsActive
        };

        protected override void Normalize(SaveEquipmentTypeRequest r)
        {
            r.Name = Check.Clean(r.Name);
            r.Instructions = Check.Clean(r.Instructions);
        }

        protected override async Task ValidateAsync(SaveEquipmentTypeRequest r, EquipmentType? current, List<string> errors, CancellationToken ct)
        {
            Check.Text(errors, r.Name, "El nombre", 100, true);
            Check.Defined(errors, r.DefaultLevel, "El nivel");
            Check.Defined(errors, r.DefaultFrequencyMonths, "La frecuencia");

            var id = current?.Id ?? 0;
            if (r.Name is not null && await Db.EquipmentTypes.AnyAsync(x => x.Name == r.Name && x.Id != id, ct))
                errors.Add($"Ya existe un tipo de equipo con el nombre '{r.Name}'.");
        }

        protected override void Apply(SaveEquipmentTypeRequest r, EquipmentType e)
        {
            e.Name = r.Name!;
            e.DefaultLevel = r.DefaultLevel!.Value;
            e.DefaultFrequencyMonths = r.DefaultFrequencyMonths!.Value;
            e.Instructions = r.Instructions;
            e.IsActive = r.IsActive;
        }
    }
}
