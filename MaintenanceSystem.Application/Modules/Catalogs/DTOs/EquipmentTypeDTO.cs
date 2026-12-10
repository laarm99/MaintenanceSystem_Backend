using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Modules.Catalogs.DTOs
{
    public class EquipmentTypeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DifficultyLevel DefaultLevel { get; set; }
        public MaintenanceFrequency DefaultFrequencyMonths { get; set; }
        public string? Instructions { get; set; }
        public bool IsActive { get; set; }
    }

    public class SaveEquipmentTypeRequest
    {
        public string? Name { get; set; }
        public DifficultyLevel? DefaultLevel { get; set; }
        public MaintenanceFrequency? DefaultFrequencyMonths { get; set; }
        public string? Instructions { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
