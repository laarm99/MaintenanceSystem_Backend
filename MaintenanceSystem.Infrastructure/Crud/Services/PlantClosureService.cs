using MaintenanceSystem.Application.Modules.Catalogs.DTOs;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Crud.Services
{
    internal sealed class PlantClosureService(ProjectDbContext db)
        : CrudService<PlantClosure, PlantClosureDTO, SavePlantClosureRequest>(db)
    {
        protected override string EntityLabel => "El cierre o festivo";

        protected override IQueryable<PlantClosure> ReadQuery => Db.PlantClosures.Include(x => x.Plant);

        protected override IQueryable<PlantClosure> Sort(IQueryable<PlantClosure> query) =>
            query.OrderByDescending(x => x.StartDate);

        protected override PlantClosureDTO ToDto(PlantClosure x) => new()
        {
            Id = x.Id,
            PlantId = x.PlantId,
            PlantCode = x.Plant?.Code,
            Type = x.Type,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            Description = x.Description
        };

        protected override void Normalize(SavePlantClosureRequest r)
        {
            r.Description = Check.Clean(r.Description);
            r.EndDate ??= r.StartDate;
        }

        protected override async Task ValidateAsync(SavePlantClosureRequest r, PlantClosure? current, List<string> errors, CancellationToken ct)
        {
            Check.Defined(errors, r.Type, "El tipo");
            Check.Required(errors, r.StartDate, "La fecha de inicio");
            Check.Text(errors, r.Description, "La descripción", 200, true);

            if (r.StartDate is not null && r.EndDate < r.StartDate)
                errors.Add("La fecha de fin no puede ser anterior a la de inicio.");

            if (r.PlantId is not null && !await Db.Plants.AnyAsync(x => x.Id == r.PlantId, ct))
                errors.Add("La planta no existe.");
        }

        protected override void Apply(SavePlantClosureRequest r, PlantClosure e)
        {
            e.PlantId = r.PlantId;
            e.Type = r.Type!.Value;
            e.StartDate = r.StartDate!.Value;
            e.EndDate = r.EndDate!.Value;
            e.Description = r.Description!;
        }
    }
}
