using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Modules.Equipments.DTOs
{
    public class EquipmentDTO
    {
        public int Id { get; set; }
        public int PlantId { get; set; }
        public string PlantCode { get; set; } = string.Empty;
        public int EquipmentTypeId { get; set; }
        public string EquipmentTypeName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
        public DifficultyLevel Level { get; set; }
        public MaintenanceFrequency FrequencyMonths { get; set; }
        public DateOnly? LastDoneDate { get; set; }
        public DateOnly NextDueMonth { get; set; }
        public bool IsActive { get; set; }
    }

    public class SaveEquipmentRequest
    {
        public int PlantId { get; set; }
        public int EquipmentTypeId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }

        /// <summary>Null = inherited from the equipment type.</summary>
        public DifficultyLevel? Level { get; set; }

        /// <summary>Null = inherited from the equipment type.</summary>
        public MaintenanceFrequency? FrequencyMonths { get; set; }

        public DateOnly? LastDoneDate { get; set; }

        /// <summary>Null = calculated from the last done date and the frequency.</summary>
        public DateOnly? NextDueMonth { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
