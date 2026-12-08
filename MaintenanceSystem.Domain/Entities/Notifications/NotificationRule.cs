using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Entities.Common;
using MaintenanceSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Notifications
{
    [Table(DbTables.CfgNotificationRule)]
    public class NotificationRule : AuditableEntity
    {
        // Null applies to every site.
        [Column("SITE_ID")]
        public int? SiteId { get; set; }

        [Column("EVENT")]
        public NotificationEvent Event { get; set; }

        // Days relative to SCHEDULED_DATE (-7, -2, 0). Null for immediate events.
        [Column("DAYS_OFFSET")]
        public int? DaysOffset { get; set; }

        [Column("REPEAT_DAILY")]
        public bool RepeatDaily { get; set; }

        [Column("NOTIFY_ASSIGNEE")]
        public bool NotifyAssignee { get; set; } = true;

        // Semicolon-separated list.
        [Column("EXTRA_EMAILS")]
        public string? ExtraEmails { get; set; }

        [Column("MIN_CRITICALITY")]
        public CriticalityLevel? MinCriticality { get; set; }

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; } = true;

        public Site? Site { get; set; }
    }
}
