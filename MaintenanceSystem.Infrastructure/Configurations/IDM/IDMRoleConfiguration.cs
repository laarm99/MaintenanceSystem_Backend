using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.IDM;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.IDM
{
    public class IDMRoleConfiguration : IEntityTypeConfiguration<IDMRole>
    {
        public const int AdminId = 1;
        public const int ReadOnlyId = 2;

        public void Configure(EntityTypeBuilder<IDMRole> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.HasIndex(x => x.Name)
                   .IsUnique();

            builder.HasData(
                new IDMRole { Id = AdminId, Name = RoleNames.Admin },
                new IDMRole { Id = ReadOnlyId, Name = RoleNames.ReadOnly });
        }
    }
}
