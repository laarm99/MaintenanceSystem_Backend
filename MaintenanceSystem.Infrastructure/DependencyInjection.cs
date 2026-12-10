using MaintenanceSystem.Application.Modules.Catalogs.DTOs;
using MaintenanceSystem.Application.Modules.Common;
using MaintenanceSystem.Application.Modules.Equipments.DTOs;
using MaintenanceSystem.Application.Modules.Imports;
using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Infrastructure.Crud.Services;
using MaintenanceSystem.Infrastructure.Imports;
using MaintenanceSystem.Infrastructure.Imports.Importers;
using MaintenanceSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MaintenanceSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ProjectDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.MigrationsHistoryTable(DbTables.MigrationsHistory)));

            services.AddCrudServices();
            services.AddImports();

            return services;
        }

        private static IServiceCollection AddCrudServices(this IServiceCollection services)
        {
            services.AddScoped<ICrudService<PlantDTO, SavePlantRequest>, PlantService>();
            services.AddScoped<ICrudService<EquipmentTypeDTO, SaveEquipmentTypeRequest>, EquipmentTypeService>();
            services.AddScoped<ICrudService<PlantClosureDTO, SavePlantClosureRequest>, PlantClosureService>();
            services.AddScoped<ICrudService<EquipmentDTO, SaveEquipmentRequest>, EquipmentService>();
            services.AddScoped<ILookupService, LookupService>();

            return services;
        }

        private static IServiceCollection AddImports(this IServiceCollection services)
        {
            services.AddScoped<IEntityImporter, PlantsImporter>();
            services.AddScoped<IEntityImporter, EquipmentTypesImporter>();
            services.AddScoped<IEntityImporter, PlantClosuresImporter>();
            services.AddScoped<IEntityImporter, EquipmentImporter>();
            services.AddScoped<IImportService, ImportService>();

            return services;
        }
    }
}