using MaintenanceSystem.Domain.Entities.Audit;
using MaintenanceSystem.Domain.Entities.Catalogs;
using MaintenanceSystem.Domain.Entities.Equipments;
using MaintenanceSystem.Domain.Entities.IDM;
using MaintenanceSystem.Domain.Entities.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Persistence
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options)
        {
        }

        // IDM
        public DbSet<IDMAccount> IDMAccounts { get; set; }
        public DbSet<IDMRole> IDMRoles { get; set; }
        public DbSet<IDMAccountRole> IDMAccountRoles { get; set; }
        public DbSet<IDMAccountPlant> IDMAccountPlants { get; set; }

        // Catalogs
        public DbSet<Plant> Plants { get; set; }
        public DbSet<EquipmentType> EquipmentTypes { get; set; }
        public DbSet<PlantClosure> PlantClosures { get; set; }

        // Maintenance
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<MaintenanceRecord> Maintenances { get; set; }

        // Audit
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProjectDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
