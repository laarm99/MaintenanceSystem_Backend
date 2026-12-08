using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.IDM
{
    // Sites an account (Planner/Executor) is allowed to work with.
    [Table(DbTables.IdmAccountSite)]
    public class IDMAccountSite
    {
        [Column("ACCOUNT_ID")]
        public int AccountId { get; set; }

        [Column("SITE_ID")]
        public int SiteId { get; set; }

        public IDMAccount Account { get; set; } = null!;

        public Site Site { get; set; } = null!;
    }
}
