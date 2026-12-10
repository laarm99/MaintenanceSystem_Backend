using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Common;
using MaintenanceSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Catalogs
{
    /// <summary>
    /// Equipment type. Its level and frequency are the defaults inherited by new equipment.
    /// </summary>
    [Table(DbTables.CatEquipmentType)]
    public class EquipmentType : Entity
    {
        [Column("NAME")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Column("DEFAULT_LEVEL")]
        public DifficultyLevel DefaultLevel { get; set; } = DifficultyLevel.Level1;

        [Column("DEFAULT_FREQUENCY_MONTHS")]
        public MaintenanceFrequency DefaultFrequencyMonths { get; set; } = MaintenanceFrequency.Monthly;

        [Column("INSTRUCTIONS")]
        public string? Instructions { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; } = true;
    }
}
