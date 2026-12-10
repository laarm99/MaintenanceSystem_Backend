using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Maintenance;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Maintenance
{
    public class MaintenanceRecordConfiguration : IEntityTypeConfiguration<MaintenanceRecord>
    {
        public void Configure(EntityTypeBuilder<MaintenanceRecord> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.PeriodMonth)
                   .IsRequired();

            builder.Property(x => x.Points)
                   .IsRequired();

            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion(new TextEnumConverter<MaintenanceStatus>(EnumTextMaps.MaintenanceStatus))
                   .HasMaxLength(20);

            builder.Property(x => x.Comment)
                   .HasMaxLength(500);

            builder.HasIndex(x => new { x.EquipmentId, x.PeriodMonth })
                   .IsUnique();

            builder.HasIndex(x => new { x.AssignedAccountId, x.PeriodMonth });

            builder.HasIndex(x => new { x.Status, x.PeriodMonth });

            builder.HasOne(x => x.Equipment)
                   .WithMany()
                   .HasForeignKey(x => x.EquipmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AssignedAccount)
                   .WithMany()
                   .HasForeignKey(x => x.AssignedAccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CompletedByAccount)
                   .WithMany()
                   .HasForeignKey(x => x.CompletedByAccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasCheck(DbTables.MntMaintenance, "PERIOD_MONTH", CheckSql.FirstDayOfMonth("PERIOD_MONTH"));
            builder.HasCheck(DbTables.MntMaintenance, "POINTS", CheckSql.In("POINTS", CheckSql.Levels));
            builder.HasCheck(DbTables.MntMaintenance, "STATUS", CheckSql.In("STATUS", EnumTextMaps.SqlList(EnumTextMaps.MaintenanceStatus)));
        }
    }
}
