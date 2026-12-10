namespace MaintenanceSystem.Infrastructure.Configurations.Common
{
    /// <summary>
    /// Shared SQL fragments for check constraints.
    /// </summary>
    internal static class CheckSql
    {
        public const string Levels = "1,2,3";
        public const string Frequencies = "1,2,3,4,6,12";

        public static string In(string column, string values) => $"[{column}] IN ({values})";

        public static string FirstDayOfMonth(string column) => $"DAY([{column}]) = 1";
    }
}
