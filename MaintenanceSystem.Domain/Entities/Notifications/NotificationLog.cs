using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Maintenance;
using MaintenanceSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Notifications
{
    [Table(DbTables.NtfNotificationLog)]
    public class NotificationLog
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("MAINTENANCE_ACTIVITY_ID")]
        public int MaintenanceActivityId { get; set; }

        [Column("NOTIFICATION_RULE_ID")]
        public int? NotificationRuleId { get; set; }

        [Column("EVENT")]
        public NotificationEvent Event { get; set; }

        // Logical day of the notice; unique per activity and event to avoid duplicate emails.
        [Column("SEND_DAY")]
        public DateOnly SendDay { get; set; }

        [Column("RECIPIENTS")]
        public string Recipients { get; set; } = string.Empty;

        [Column("SENT_DATE")]
        public DateTime? SentDate { get; set; }

        [Column("STATUS")]
        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

        [Column("ERROR_MESSAGE")]
        public string? ErrorMessage { get; set; }

        public MaintenanceActivity MaintenanceActivity { get; set; } = null!;

        public NotificationRule? NotificationRule { get; set; }
    }
}
