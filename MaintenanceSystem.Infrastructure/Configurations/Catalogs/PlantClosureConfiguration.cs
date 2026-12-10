using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Catalogs
{
    public class PlantClosureConfiguration : IEntityTypeConfiguration<PlantClosure>
    {
        public void Configure(EntityTypeBuilder<PlantClosure> builder)
        {
            builder.ConfigureKey();

            builder.Property(x => x.Type)
                   .IsRequired()
                   .HasConversion(new TextEnumConverter<ClosureType>(EnumTextMaps.ClosureType))
                   .HasMaxLength(20);

            builder.Property(x => x.StartDate)
                   .IsRequired();

            builder.Property(x => x.EndDate)
                   .IsRequired();

            builder.Property(x => x.Description)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasOne(x => x.Plant)
                   .WithMany()
                   .HasForeignKey(x => x.PlantId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.StartDate, x.EndDate });

            builder.HasCheck(DbTables.CatPlantClosure, "DATES", "[END_DATE] >= [START_DATE]");
            builder.HasCheck(DbTables.CatPlantClosure, "TYPE", CheckSql.In("TYPE", EnumTextMaps.SqlList(EnumTextMaps.ClosureType)));
        }
    }
}
