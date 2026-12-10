namespace MaintenanceSystem.Domain.Enums
{
    /// <summary>
    /// Value = number of months between maintenances (stored as int).
    /// </summary>
    public enum MaintenanceFrequency
    {
        Monthly = 1,
        Bimonthly = 2,
        Quarterly = 3,
        FourMonthly = 4,
        Semiannual = 6,
        Annual = 12
    }
}
