using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Common;
using MaintenanceSystem.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Catalogs
{
    /// <summary>
    /// Plant closure or holiday. PlantId null means it applies to all plants.
    /// </summary>
    [Table(DbTables.CatPlantClosure)]
    public class PlantClosure : Entity
    {
        [Column("PLANT_ID")]
        public int? PlantId { get; set; }

        [Column("TYPE")]
        public ClosureType Type { get; set; }

        [Column("START_DATE")]
        public DateOnly StartDate { get; set; }

        [Column("END_DATE")]
        public DateOnly EndDate { get; set; }

        [Column("DESCRIPTION")]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public Plant? Plant { get; set; }
    }
}
