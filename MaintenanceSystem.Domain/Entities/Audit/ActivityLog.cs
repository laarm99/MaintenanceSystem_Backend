using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.IDM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Audit
{
    /// <summary>
    /// Activity log: who did what and when (CRUD, logins, sent emails, process runs).
    /// </summary>
    [Table(DbTables.AudActivityLog)]
    public class ActivityLog
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("ACCOUNT_ID")]
        public int? AccountId { get; set; }

        [Column("OCCURRED_AT")]
        public DateTime OccurredAt { get; set; }

        [Column("ACTION")]
        [MaxLength(50)]
        public string Action { get; set; } = string.Empty;

        [Column("ENTITY")]
        [MaxLength(50)]
        public string Entity { get; set; } = string.Empty;

        [Column("ENTITY_ID")]
        public int? EntityId { get; set; }

        /// <summary>
        /// JSON with the details of the action (changed values, recipients, etc.).
        /// </summary>
        [Column("DETAIL")]
        public string? Detail { get; set; }

        public IDMAccount? Account { get; set; }
    }
}
