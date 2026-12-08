using MaintenanceSystem.Domain.Entities.Notifications;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Notifications
{
    public class NotificationRuleConfiguration : IEntityTypeConfiguration<NotificationRule>
    {
        public void Configure(EntityTypeBuilder<NotificationRule> builder)
        {
            builder.ConfigureAuditable();

            builder.Property(x => x.Event)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(x => x.RepeatDaily)
                   .IsRequired();

            builder.Property(x => x.NotifyAssignee)
                   .IsRequired();

            builder.Property(x => x.ExtraEmails)
                   .HasMaxLength(500);

            builder.Property(x => x.MinCriticality)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasIndex(x => new { x.SiteId, x.Event });

            builder.HasOne(x => x.Site)
                   .WithMany()
                   .HasForeignKey(x => x.SiteId)
                   .OnDelete(DeleteBehavior.Restrict);

            var id = 0;
            NotificationRule Seed(NotificationEvent evt, int? daysOffset, bool repeatDaily) => new()
            {
                Id = ++id,
                Event = evt,
                DaysOffset = daysOffset,
                RepeatDaily = repeatDaily,
                NotifyAssignee = true,
                IsActive = true,
                CreatedDate = SeedData.CreatedDate,
                CreatedBy = SeedData.CreatedBy
            };

            builder.HasData(
                Seed(NotificationEvent.OneWeek, -7, false),
                Seed(NotificationEvent.TwoDays, -2, false),
                Seed(NotificationEvent.DueDay, 0, false),
                Seed(NotificationEvent.Overdue, 1, true),
                Seed(NotificationEvent.Rescheduled, null, false));
        }
    }
}
