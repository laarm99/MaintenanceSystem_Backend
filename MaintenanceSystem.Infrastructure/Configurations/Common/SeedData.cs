namespace MaintenanceSystem.Infrastructure.Configurations.Common
{
    // Fixed values so HasData seeds don't change between migrations.
    internal static class SeedData
    {
        public static readonly DateTime CreatedDate = new(2026, 12, 8);
        public const string CreatedBy = "SYSTEM";
    }
}
