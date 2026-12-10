using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.IDM
{
    [Table(DbTables.IdmAccount)]
    public class IDMAccount : Entity
    {
        /// <summary>
        /// Windows user (DOMAIN\user) used by Windows authentication.
        /// </summary>
        [Column("DOMAIN_USER_NAME")]
        [MaxLength(50)]
        public string DomainUserName { get; set; } = string.Empty;

        [Column("EMAIL")]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Column("DISPLAY_NAME")]
        [MaxLength(150)]
        public string DisplayName { get; set; } = string.Empty;

        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; } = true;

        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        [Column("LAST_LOGIN_AT")]
        public DateTime? LastLoginAt { get; set; }

        public ICollection<IDMAccountRole> AccountRoles { get; set; } = new List<IDMAccountRole>();

        public ICollection<IDMAccountPlant> AccountPlants { get; set; } = new List<IDMAccountPlant>();
    }
}
