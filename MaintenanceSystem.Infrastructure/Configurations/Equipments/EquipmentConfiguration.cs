using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Equipments;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Equipments
{
    public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
    {
        public void Configure(EntityTypeBuilder<Equipment> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.Code)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Location)
                   .HasMaxLength(150);

            builder.Property(x => x.Level)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.FrequencyMonths)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.NextDueMonth)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasIndex(x => x.Code)
                   .IsUnique();

            builder.HasIndex(x => new { x.NextDueMonth, x.IsActive });

            builder.HasOne(x => x.Plant)
                   .WithMany()
                   .HasForeignKey(x => x.PlantId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.EquipmentType)
                   .WithMany()
                   .HasForeignKey(x => x.EquipmentTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasCheck(DbTables.MntEquipment, "LEVEL", CheckSql.In("LEVEL", CheckSql.Levels));
            builder.HasCheck(DbTables.MntEquipment, "FREQUENCY_MONTHS", CheckSql.In("FREQUENCY_MONTHS", CheckSql.Frequencies));
            builder.HasCheck(DbTables.MntEquipment, "NEXT_DUE_MONTH", CheckSql.FirstDayOfMonth("NEXT_DUE_MONTH"));
        }
    }
}
