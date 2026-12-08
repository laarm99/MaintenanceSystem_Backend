using MaintenanceSystem.Domain.Entities.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Notifications
{
    public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
    {
        public void Configure(EntityTypeBuilder<NotificationLog> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.Event)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(x => x.SendDay)
                   .IsRequired();

            builder.Property(x => x.Recipients)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(x => x.ErrorMessage)
                   .HasMaxLength(1000);

            builder.HasIndex(x => new { x.MaintenanceActivityId, x.Event, x.SendDay })
                   .IsUnique();

            builder.HasOne(x => x.MaintenanceActivity)
                   .WithMany()
                   .HasForeignKey(x => x.MaintenanceActivityId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.NotificationRule)
                   .WithMany()
                   .HasForeignKey(x => x.NotificationRuleId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
