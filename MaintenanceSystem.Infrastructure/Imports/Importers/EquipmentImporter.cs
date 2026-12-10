using MaintenanceSystem.Application.Modules.Imports;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Entities.Equipments;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Domain.Rules;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Imports.Importers
{
    /// <summary>
    /// Bulk load of equipment (Excel template: plant, type, code, name, location, level, frequency, last done date).
    /// </summary>
    internal sealed class EquipmentImporter : EntityImporter
    {
        public override ImportType Type => ImportType.Equipment;

        public override int Order => 4;

        public override IReadOnlyList<ImportType> DependsOn => [ImportType.Plants, ImportType.EquipmentTypes];

        public override IReadOnlyList<ImportColumn> Columns { get; } =
        [
            ImportColumn.Text("PLANT_CODE", true, "Código de la planta (debe existir).", "J1"),
            ImportColumn.Text("EQUIPMENT_TYPE", true, "Nombre del tipo de equipo (debe existir).", "Switch"),
            ImportColumn.Text("CODE", true, "Código único del equipo (máx. 50).", "SW-J1-001"),
            ImportColumn.Text("NAME", true, "Nombre del equipo (máx. 150).", "Switch principal"),
            ImportColumn.Text("LOCATION", false, "Ubicación libre (máx. 150).", "IDF 2"),
            ImportColumn.NumericEnum<DifficultyLevel>("LEVEL", false, "Nivel 1, 2 o 3. Vacío = nivel del tipo.", "2"),
            ImportColumn.NumericEnum<MaintenanceFrequency>("FREQUENCY_MONTHS", false, "Frecuencia en meses. Vacío = frecuencia del tipo.", "6"),
            ImportColumn.Date("LAST_DONE_DATE", false, "Última fecha realizada (AAAA-MM-DD). Vacío = toca este mes.", "2026-10-15"),
            ImportColumn.Boolean("IS_ACTIVE", "Activo. Vacío = SI.", "SI")
        ];

        public override async Task ProcessAsync(IReadOnlyList<ImportRow> rows, ImportContext context, CancellationToken cancellationToken)
        {
            var db = context.Db;
            var plants = await db.Plants.ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var types = await db.EquipmentTypes.ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var existing = await db.Equipments.ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows)
            {
                var plantCode = row.Code("PLANT_CODE", 10, true);
                var typeName = row.Text("EQUIPMENT_TYPE", 100, true);
                var code = row.Code("CODE", 50, true);
                var name = row.Text("NAME", 150, true);
                var location = row.Text("LOCATION", 150);
                var level = row.NumericEnum<DifficultyLevel>("LEVEL", false);
                var frequency = row.NumericEnum<MaintenanceFrequency>("FREQUENCY_MONTHS", false);
                var lastDoneDate = row.Date("LAST_DONE_DATE", false);
                var isActive = row.Bool("IS_ACTIVE", true);

                Plant? plant = null;
                if (plantCode is not null && !plants.TryGetValue(plantCode, out plant))
                    row.AddError($"PLANT_CODE: la planta '{plantCode}' no existe.");

                EquipmentType? type = null;
                if (typeName is not null && !types.TryGetValue(typeName, out type))
                    row.AddError($"EQUIPMENT_TYPE: el tipo de equipo '{typeName}' no existe.");

                row.Key = code ?? string.Empty;
                if (code is not null) row.EnsureUnique(seen, code);
                if (row.HasErrors) continue;

                var isNew = !existing.TryGetValue(code!, out var equipment);
                equipment ??= new Equipment { Code = code! };
                equipment.PlantId = plant!.Id;
                equipment.EquipmentTypeId = type!.Id;
                equipment.Name = name!;
                equipment.Location = location;
                equipment.Level = level ?? type.DefaultLevel;
                equipment.FrequencyMonths = frequency ?? type.DefaultFrequencyMonths;
                equipment.LastDoneDate = lastDoneDate;
                equipment.NextDueMonth = MaintenanceSchedule.NextDueMonth(lastDoneDate, equipment.FrequencyMonths);
                equipment.IsActive = isActive;

                if (isNew) existing[code!] = equipment;
                Track(context, row, equipment, isNew);
            }
        }
    }
}
