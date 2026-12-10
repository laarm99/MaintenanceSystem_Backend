namespace MaintenanceSystem.Domain.Constants
{
    /// <summary>
    /// Role names as stored in MNTSYS_IDM_ROLE.NAME; use them in [Authorize(Roles = ...)].
    /// </summary>
    public static class RoleNames
    {
        public const string Admin = "ADMIN";
        public const string ReadOnly = "READONLY";
    }
}
