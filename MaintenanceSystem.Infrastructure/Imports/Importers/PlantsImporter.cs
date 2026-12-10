using MaintenanceSystem.Application.Modules.Imports;
using MaintenanceSystem.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Imports.Importers
{
    internal sealed class PlantsImporter : EntityImporter
    {
        public override ImportType Type => ImportType.Plants;

        public override int Order => 1;

        public override IReadOnlyList<ImportColumn> Columns { get; } =
        [
            ImportColumn.Text("CODE", true, "Código único de la planta (máx. 10).", "J1"),
            ImportColumn.Text("NAME", true, "Nombre de la planta (máx. 100).", "Planta J1"),
            ImportColumn.Boolean("IS_ACTIVE", "Activa. Vacío = SI.", "SI")
        ];

        public override async Task ProcessAsync(IReadOnlyList<ImportRow> rows, ImportContext context, CancellationToken cancellationToken)
        {
            var existing = await context.Db.Plants.ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows)
            {
                var code = row.Code("CODE", 10, true);
                var name = row.Text("NAME", 100, true);
                var isActive = row.Bool("IS_ACTIVE", true);

                row.Key = code ?? string.Empty;
                if (code is not null) row.EnsureUnique(seen, code);
                if (row.HasErrors) continue;

                var isNew = !existing.TryGetValue(code!, out var plant);
                plant ??= new Plant { Code = code! };
                plant.Name = name!;
                plant.IsActive = isActive;

                if (isNew) existing[code!] = plant;
                Track(context, row, plant, isNew);
            }
        }
    }
}
