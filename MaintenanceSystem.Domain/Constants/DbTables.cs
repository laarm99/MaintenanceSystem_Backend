namespace MaintenanceSystem.Domain.Constants
{
    /// <summary>
    /// Table names follow APP_TYPE_NAME so this app's tables can live in a shared database.
    /// </summary>
    public static class DbTables
    {
        public const string AppPrefix = "MNTSYS";

        public const string MigrationsHistory = AppPrefix + "_EF_MIGRATIONS_HISTORY";

        // IDM: identity, roles and plants covered by each account
        public const string IdmAccount = AppPrefix + "_IDM_ACCOUNT";
        public const string IdmRole = AppPrefix + "_IDM_ROLE";
        public const string IdmAccountRole = AppPrefix + "_IDM_ACCOUNT_ROLE";
        public const string IdmAccountPlant = AppPrefix + "_IDM_ACCOUNT_PLANT";

        // CAT: catalogs
        public const string CatPlant = AppPrefix + "_CAT_PLANT";
        public const string CatEquipmentType = AppPrefix + "_CAT_EQUIPMENT_TYPE";
        public const string CatPlantClosure = AppPrefix + "_CAT_PLANT_CLOSURE";

        // MNT: equipment and maintenance operation
        public const string MntEquipment = AppPrefix + "_MNT_EQUIPMENT";
        public const string MntMaintenance = AppPrefix + "_MNT_MAINTENANCE";

        // AUD: activity log
        public const string AudActivityLog = AppPrefix + "_AUD_ACTIVITY_LOG";
    }
}
