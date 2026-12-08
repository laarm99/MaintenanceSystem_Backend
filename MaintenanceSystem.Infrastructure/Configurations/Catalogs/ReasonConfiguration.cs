using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Configurations.Catalogs
{
    public class ReasonConfiguration : IEntityTypeConfiguration<Reason>
    {
        public void Configure(EntityTypeBuilder<Reason> builder)
        {
            builder.ConfigureAuditable();

            builder.Property(x => x.Type)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(x => x.Code)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(x => x.Description)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasIndex(x => new { x.Type, x.Code })
                   .IsUnique();

            var id = 0;
            Reason Seed(ReasonType type, string code, string description) => new()
            {
                Id = ++id,
                Type = type,
                Code = code,
                Description = description,
                IsActive = true,
                CreatedDate = SeedData.CreatedDate,
                CreatedBy = SeedData.CreatedBy
            };

            builder.HasData(
                Seed(ReasonType.NotPerformed, "NO_ACCESS", "Falta de acceso al equipo"),
                Seed(ReasonType.NotPerformed, "SPARE_PART", "Falta de refacción"),
                Seed(ReasonType.NotPerformed, "PRODUCTION", "Producción no liberó el equipo"),
                Seed(ReasonType.NotPerformed, "TECH_UNAVAILABLE", "Técnico no disponible"),
                Seed(ReasonType.NotPerformed, "PLANT_SHUTDOWN", "Cierre de planta"),
                Seed(ReasonType.NotPerformed, "OTHER", "Otro"),
                Seed(ReasonType.Reschedule, "PRODUCTION", "Solicitud de producción"),
                Seed(ReasonType.Reschedule, "TECH_UNAVAILABLE", "Técnico no disponible"),
                Seed(ReasonType.Reschedule, "PLANT_SHUTDOWN", "Cierre de planta"),
                Seed(ReasonType.Reschedule, "OVERLAP", "Empalme con otra actividad"),
                Seed(ReasonType.Reschedule, "OTHER", "Otro"),
                Seed(ReasonType.Cancel, "EQUIPMENT_RETIRED", "Equipo dado de baja o reemplazado"),
                Seed(ReasonType.Cancel, "DUPLICATED", "Actividad duplicada"),
                Seed(ReasonType.Cancel, "OTHER", "Otro"));
        }
    }
}
