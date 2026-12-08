using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Catalogs
{
    public class TechnicianProfileConfiguration : IEntityTypeConfiguration<TechnicianProfile>
    {
        public void Configure(EntityTypeBuilder<TechnicianProfile> builder)
        {
            builder.ConfigureAuditable();

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasIndex(x => x.AccountId)
                   .IsUnique();

            builder.HasOne(x => x.Account)
                   .WithMany()
                   .HasForeignKey(x => x.AccountId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.DefaultPlant)
                   .WithMany()
                   .HasForeignKey(x => x.DefaultPlantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
