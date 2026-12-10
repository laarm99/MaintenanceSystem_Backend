using MaintenanceSystem.Application.Modules.Imports;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Imports.Importers
{
    internal sealed class EquipmentTypesImporter : EntityImporter
    {
        public override ImportType Type => ImportType.EquipmentTypes;

        public override int Order => 2;

        public override IReadOnlyList<ImportColumn> Columns { get; } =
        [
            ImportColumn.Text("NAME", true, "Nombre único del tipo de equipo (máx. 100).", "Switch"),
            ImportColumn.NumericEnum<DifficultyLevel>("DEFAULT_LEVEL", true, "Nivel por defecto (1, 2 o 3 = puntos de carga).", "2"),
            ImportColumn.NumericEnum<MaintenanceFrequency>("DEFAULT_FREQUENCY_MONTHS", true, "Frecuencia por defecto en meses.", "6"),
            ImportColumn.Text("INSTRUCTIONS", false, "Instrucciones de qué revisar en el mantenimiento."),
            ImportColumn.Boolean("IS_ACTIVE", "Activo. Vacío = SI.", "SI")
        ];

        public override async Task ProcessAsync(IReadOnlyList<ImportRow> rows, ImportContext context, CancellationToken cancellationToken)
        {
            var existing = await context.Db.EquipmentTypes.ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows)
            {
                var name = row.Text("NAME", 100, true);
                var level = row.NumericEnum<DifficultyLevel>("DEFAULT_LEVEL", true);
                var frequency = row.NumericEnum<MaintenanceFrequency>("DEFAULT_FREQUENCY_MONTHS", true);
                var instructions = row.Text("INSTRUCTIONS", 4000);
                var isActive = row.Bool("IS_ACTIVE", true);

                row.Key = name ?? string.Empty;
                if (name is not null) row.EnsureUnique(seen, name);
                if (row.HasErrors) continue;

                var isNew = !existing.TryGetValue(name!, out var type);
                type ??= new EquipmentType { Name = name! };
                type.DefaultLevel = level!.Value;
                type.DefaultFrequencyMonths = frequency!.Value;
                type.Instructions = instructions;
                type.IsActive = isActive;

                if (isNew) existing[name!] = type;
                Track(context, row, type, isNew);
            }
        }
    }
}
