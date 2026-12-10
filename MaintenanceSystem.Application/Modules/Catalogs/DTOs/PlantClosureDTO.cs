using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Modules.Catalogs.DTOs
{
    public class PlantClosureDTO
    {
        public int Id { get; set; }
        public int? PlantId { get; set; }
        public string? PlantCode { get; set; }
        public ClosureType Type { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class SavePlantClosureRequest
    {
        /// <summary>Null = applies to all plants.</summary>
        public int? PlantId { get; set; }
        public ClosureType? Type { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string? Description { get; set; }
    }
}
