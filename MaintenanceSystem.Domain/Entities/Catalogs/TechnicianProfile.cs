using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Common;
using MaintenanceSystem.Domain.Entities.IDM;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Catalogs
{
    // Load-balancing data for an Executor account (1:1 with the account).
    [Table(DbTables.CatTechnicianProfile)]
    public class TechnicianProfile : AuditableEntity
    {
        [Column("ACCOUNT_ID")]
        public int AccountId { get; set; }

        // Optional: balancing is based on the count of activities per criticality level.
        [Column("WEEKLY_CAPACITY_MINUTES")]
        public int? WeeklyCapacityMinutes { get; set; }

        [Column("DEFAULT_PLANT_ID")]
        public int? DefaultPlantId { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; } = true;

        public IDMAccount Account { get; set; } = null!;

        public Plant? DefaultPlant { get; set; }
    }
}
