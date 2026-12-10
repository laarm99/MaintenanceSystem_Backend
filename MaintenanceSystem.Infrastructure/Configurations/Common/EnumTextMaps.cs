using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Infrastructure.Configurations.Common
{
    /// <summary>
    /// Text stored in the database for enums that are saved as strings.
    /// </summary>
    public static class EnumTextMaps
    {
        public static readonly IReadOnlyDictionary<MaintenanceStatus, string> MaintenanceStatus =
            new Dictionary<MaintenanceStatus, string>
            {
                [Domain.Enums.MaintenanceStatus.Pending] = "Pendiente",
                [Domain.Enums.MaintenanceStatus.Done] = "Realizado",
                [Domain.Enums.MaintenanceStatus.Overdue] = "Atrasado",
                [Domain.Enums.MaintenanceStatus.DoneLate] = "RealizadoConAtraso",
                [Domain.Enums.MaintenanceStatus.NotDone] = "NoRealizado"
            };

        public static readonly IReadOnlyDictionary<ClosureType, string> ClosureType =
            new Dictionary<ClosureType, string>
            {
                [Domain.Enums.ClosureType.PlantClosure] = "Cierre",
                [Domain.Enums.ClosureType.Holiday] = "Festivo"
            };

        /// <summary>
        /// SQL IN list for check constraints, e.g. 'Cierre','Festivo'.
        /// </summary>
        public static string SqlList<TEnum>(IReadOnlyDictionary<TEnum, string> map) where TEnum : struct, Enum
        {
            return string.Join(",", map.Values.Select(x => $"'{x}'"));
        }
    }
}
