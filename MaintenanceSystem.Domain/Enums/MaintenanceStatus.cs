namespace MaintenanceSystem.Domain.Enums
{
    // Upcoming and Overdue are computed from SCHEDULED_DATE for display; they are never stored.
    public enum MaintenanceStatus
    {
        Scheduled,
        Upcoming,
        InProgress,
        Completed,
        Overdue,
        NotPerformed,
        Cancelled
    }
}
