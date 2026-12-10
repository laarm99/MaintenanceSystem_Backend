using MaintenanceSystem.Domain.Entities.IDM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.IDM
{
    public class IDMAccountPlantConfiguration : IEntityTypeConfiguration<IDMAccountPlant>
    {
        public void Configure(EntityTypeBuilder<IDMAccountPlant> builder)
        {
            builder.HasKey(x => new { x.AccountId, x.PlantId });

            builder.HasOne(x => x.Account)
                   .WithMany(x => x.AccountPlants)
                   .HasForeignKey(x => x.AccountId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Plant)
                   .WithMany()
                   .HasForeignKey(x => x.PlantId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
