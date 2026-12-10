using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Common;
using MaintenanceSystem.Domain.Entities.Equipments;
using MaintenanceSystem.Domain.Entities.IDM;
using MaintenanceSystem.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Maintenance
{
    /// <summary>
    /// One maintenance per equipment and month. Points are a copy of the equipment level at generation time.
    /// </summary>
    [Table(DbTables.MntMaintenance)]
    public class MaintenanceRecord : Entity
    {
        [Column("EQUIPMENT_ID")]
        public int EquipmentId { get; set; }

        [Column("PERIOD_MONTH")]
        public DateOnly PeriodMonth { get; set; }

        [Column("PLANNED_DATE")]
        public DateOnly? PlannedDate { get; set; }

        [Column("ASSIGNED_ACCOUNT_ID")]
        public int AssignedAccountId { get; set; }

        [Column("POINTS")]
        public int Points { get; set; }

        [Column("STATUS")]
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Pending;

        [Column("COMPLETED_AT")]
        public DateTime? CompletedAt { get; set; }

        [Column("COMPLETED_BY_ACCOUNT_ID")]
        public int? CompletedByAccountId { get; set; }

        [Column("COMMENT")]
        [MaxLength(500)]
        public string? Comment { get; set; }

        public Equipment Equipment { get; set; } = null!;

        public IDMAccount AssignedAccount { get; set; } = null!;

        public IDMAccount? CompletedByAccount { get; set; }
    }
}
