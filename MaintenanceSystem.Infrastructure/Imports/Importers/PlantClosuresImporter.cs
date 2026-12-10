using MaintenanceSystem.Application.Modules.Imports;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Imports.Importers
{
    internal sealed class PlantClosuresImporter : EntityImporter
    {
        public override ImportType Type => ImportType.PlantClosures;

        public override int Order => 3;

        public override IReadOnlyList<ImportType> DependsOn => [ImportType.Plants];

        public override IReadOnlyList<ImportColumn> Columns { get; } =
        [
            ImportColumn.Text("PLANT_CODE", false, "Código de la planta. Vacío = aplica a todas las plantas.", "J1"),
            ImportColumn.TextEnum("TYPE", true, "Tipo de día.", EnumTextMaps.ClosureType, "Festivo"),
            ImportColumn.Date("START_DATE", true, "Fecha de inicio (AAAA-MM-DD).", "2027-01-01"),
            ImportColumn.Date("END_DATE", false, "Fecha de fin. Vacío = mismo día de inicio.", "2027-01-01"),
            ImportColumn.Text("DESCRIPTION", true, "Descripción (máx. 200).", "Año nuevo")
        ];

        public override async Task ProcessAsync(IReadOnlyList<ImportRow> rows, ImportContext context, CancellationToken cancellationToken)
        {
            var plants = await context.Db.Plants.ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var existing = (await context.Db.PlantClosures.ToListAsync(cancellationToken))
                .ToDictionary(x => ClosureKey(x.PlantId, x.StartDate));
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows)
            {
                var plantCode = row.Code("PLANT_CODE", 10);
                var type = row.TextEnum("TYPE", true, EnumTextMaps.ClosureType);
                var startDate = row.Date("START_DATE", true);
                var endDate = row.Date("END_DATE", false) ?? startDate;
                var description = row.Text("DESCRIPTION", 200, true);

                Plant? plant = null;
                if (plantCode is not null && !plants.TryGetValue(plantCode, out plant))
                    row.AddError($"PLANT_CODE: la planta '{plantCode}' no existe.");

                if (startDate is not null && endDate < startDate)
                    row.AddError("END_DATE: no puede ser anterior a START_DATE.");

                row.Key = $"{plantCode ?? "*"}/{startDate:yyyy-MM-dd}";
                if (startDate is not null) row.EnsureUnique(seen, row.Key);
                if (row.HasErrors) continue;

                var key = ClosureKey(plant?.Id, startDate!.Value);
                var isNew = !existing.TryGetValue(key, out var closure);
                closure ??= new PlantClosure { PlantId = plant?.Id, StartDate = startDate.Value };
                closure.Type = type!.Value;
                closure.EndDate = endDate!.Value;
                closure.Description = description!;

                if (isNew) existing[key] = closure;
                Track(context, row, closure, isNew);
            }
        }

        /// <summary>
        /// A closure is identified by its plant (or all plants) and start date.
        /// </summary>
        private static string ClosureKey(int? plantId, DateOnly startDate) =>
            $"{plantId?.ToString() ?? "*"}|{startDate:yyyy-MM-dd}";
    }
}
