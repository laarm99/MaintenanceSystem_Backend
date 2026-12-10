using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Catalogs
{
    public class PlantConfiguration : IEntityTypeConfiguration<Plant>
    {
        public void Configure(EntityTypeBuilder<Plant> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.Code)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasIndex(x => x.Code)
                   .IsUnique();

            builder.HasData(SeedPlants());
        }

        private static IEnumerable<Plant> SeedPlants()
        {
            return Enumerable.Range(1, 6)
                             .Select(n => new Plant { Id = n, Code = $"J{n}", Name = $"Planta J{n}", IsActive = true });
        }
    }
}
