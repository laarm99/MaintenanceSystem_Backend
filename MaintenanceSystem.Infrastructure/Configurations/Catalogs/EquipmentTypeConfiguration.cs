using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Catalogs
{
    public class EquipmentTypeConfiguration : IEntityTypeConfiguration<EquipmentType>
    {
        public void Configure(EntityTypeBuilder<EquipmentType> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.DefaultLevel)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.DefaultFrequencyMonths)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasIndex(x => x.Name)
                   .IsUnique();

            builder.HasCheck(DbTables.CatEquipmentType, "DEFAULT_LEVEL", CheckSql.In("DEFAULT_LEVEL", CheckSql.Levels));
            builder.HasCheck(DbTables.CatEquipmentType, "DEFAULT_FREQUENCY_MONTHS", CheckSql.In("DEFAULT_FREQUENCY_MONTHS", CheckSql.Frequencies));
        }
    }
}
