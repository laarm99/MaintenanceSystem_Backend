using MaintenanceSystem.Domain.Entities.IDM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.IDM
{
    public class IDMAccountSiteConfiguration : IEntityTypeConfiguration<IDMAccountSite>
    {
        public void Configure(EntityTypeBuilder<IDMAccountSite> builder)
        {
            builder.HasKey(x => new { x.AccountId, x.SiteId });

            builder.HasOne(x => x.Account)
                   .WithMany()
                   .HasForeignKey(x => x.AccountId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Site)
                   .WithMany()
                   .HasForeignKey(x => x.SiteId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
