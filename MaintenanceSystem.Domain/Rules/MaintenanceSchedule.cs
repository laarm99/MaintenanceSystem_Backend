using MaintenanceSystem.Domain.Enums;
using System;

namespace MaintenanceSystem.Domain.Rules
{
    /// <summary>
    /// Month arithmetic for the maintenance schedule. Months are represented by their first day.
    /// </summary>
    public static class MaintenanceSchedule
    {
        public static DateOnly FirstOfMonth(DateOnly date) => new(date.Year, date.Month, 1);

        public static DateOnly CurrentMonth() => FirstOfMonth(DateOnly.FromDateTime(DateTime.Today));

        /// <summary>
        /// Next due month counted from the month it was done; without history it is due this month.
        /// </summary>
        public static DateOnly NextDueMonth(DateOnly? lastDoneDate, MaintenanceFrequency frequency)
        {
            return lastDoneDate is null
                ? CurrentMonth()
                : FirstOfMonth(lastDoneDate.Value).AddMonths((int)frequency);
        }
    }
}
