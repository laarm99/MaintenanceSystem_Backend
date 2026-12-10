using MaintenanceSystem.Domain.Entities.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Audit
{
    public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
    {
        public void Configure(EntityTypeBuilder<ActivityLog> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.OccurredAt)
                   .IsRequired();

            builder.Property(x => x.Action)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(x => x.Entity)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(x => x.OccurredAt);

            builder.HasIndex(x => new { x.Entity, x.EntityId });

            builder.HasOne(x => x.Account)
                   .WithMany()
                   .HasForeignKey(x => x.AccountId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
