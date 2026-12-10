namespace MaintenanceSystem.Domain.Enums
{
    /// <summary>
    /// Stored as Spanish text: Pendiente, Realizado, Atrasado, RealizadoConAtraso, NoRealizado.
    /// Done, DoneLate and NotDone are closed statuses.
    /// </summary>
    public enum MaintenanceStatus
    {
        Pending,
        Done,
        Overdue,
        DoneLate,
        NotDone
    }
}
