using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Entities.Common;
using MaintenanceSystem.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Equipments
{
    /// <summary>
    /// Physical equipment. Level and frequency come from its type but can be edited per equipment.
    /// </summary>
    [Table(DbTables.MntEquipment)]
    public class Equipment : Entity
    {
        [Column("PLANT_ID")]
        public int PlantId { get; set; }

        [Column("EQUIPMENT_TYPE_ID")]
        public int EquipmentTypeId { get; set; }

        [Column("CODE")]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Column("NAME")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column("LOCATION")]
        [MaxLength(150)]
        public string? Location { get; set; }

        [Column("LEVEL")]
        public DifficultyLevel Level { get; set; } = DifficultyLevel.Level1;

        [Column("FREQUENCY_MONTHS")]
        public MaintenanceFrequency FrequencyMonths { get; set; } = MaintenanceFrequency.Monthly;

        [Column("LAST_DONE_DATE")]
        public DateOnly? LastDoneDate { get; set; }

        /// <summary>
        /// Month (day 1) in which the next maintenance must be generated.
        /// </summary>
        [Column("NEXT_DUE_MONTH")]
        public DateOnly NextDueMonth { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; } = true;

        public Plant Plant { get; set; } = null!;

        public EquipmentType EquipmentType { get; set; } = null!;
    }
}
