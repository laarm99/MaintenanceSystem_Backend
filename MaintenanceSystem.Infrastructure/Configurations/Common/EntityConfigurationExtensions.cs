using MaintenanceSystem.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Common
{
    public static class EntityConfigurationExtensions
    {
        public static void ConfigureKey<T>(this EntityTypeBuilder<T> builder) where T : Entity
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }

        /// <summary>
        /// Adds a check constraint named CK_{TABLE}_{suffix}.
        /// </summary>
        public static void HasCheck<T>(this EntityTypeBuilder<T> builder, string table, string suffix, string sql) where T : class
        {
            builder.ToTable(t => t.HasCheckConstraint($"CK_{table}_{suffix}", sql));
        }
    }
}
