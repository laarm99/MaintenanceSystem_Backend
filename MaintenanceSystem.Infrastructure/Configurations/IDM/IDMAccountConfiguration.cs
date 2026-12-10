using MaintenanceSystem.Domain.Entities.IDM;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.IDM
{
    public class IDMAccountConfiguration : IEntityTypeConfiguration<IDMAccount>
    {
        public void Configure(EntityTypeBuilder<IDMAccount> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.DomainUserName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(x => x.DisplayName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasIndex(x => x.DomainUserName)
                   .IsUnique();

            // Email may still be unknown on first Windows login, so uniqueness ignores empty values.
            builder.HasIndex(x => x.Email)
                   .IsUnique()
                   .HasFilter("[EMAIL] <> ''");
        }
    }
}
