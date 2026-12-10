using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.IDM
{
    /// <summary>
    /// Application role. Names are defined in <see cref="RoleNames"/>.
    /// </summary>
    [Table(DbTables.IdmRole)]
    public class IDMRole : Entity
    {
        [Column("NAME")]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        public ICollection<IDMAccountRole> AccountRoles { get; set; } = new List<IDMAccountRole>();
    }
}
