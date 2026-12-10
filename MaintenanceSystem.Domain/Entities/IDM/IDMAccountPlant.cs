using MaintenanceSystem.Domain.Constants;
using MaintenanceSystem.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceSystem.Domain.Entities.IDM
{
    /// <summary>
    /// Plants covered by an account; used to balance the monthly assignment.
    /// </summary>
    [Table(DbTables.IdmAccountPlant)]
    public class IDMAccountPlant
    {
        [Column("ACCOUNT_ID")]
        public int AccountId { get; set; }

        [Column("PLANT_ID")]
        public int PlantId { get; set; }

        public IDMAccount Account { get; set; } = null!;

        public Plant Plant { get; set; } = null!;
    }
}
