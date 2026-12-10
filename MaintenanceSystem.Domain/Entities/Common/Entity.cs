using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.Common
{
    /// <summary>
    /// Base for tables with an int identity key. Changes are traced in ACTIVITY_LOG instead of audit columns.
    /// </summary>
    public abstract class Entity
    {
        [Column("ID")]
        public int Id { get; set; }
    }
}
