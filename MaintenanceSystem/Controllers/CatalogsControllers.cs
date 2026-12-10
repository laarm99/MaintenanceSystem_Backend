using MaintenanceSystem.Application.Modules.Catalogs.DTOs;
using MaintenanceSystem.Application.Modules.Common;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Web.Controllers
{
    [Route("api/catalogs/plants")]
    public class PlantsController(ICrudService<PlantDTO, SavePlantRequest> service)
        : CrudControllerBase<PlantDTO, SavePlantRequest>(service);

    [Route("api/catalogs/equipment-types")]
    public class EquipmentTypesController(ICrudService<EquipmentTypeDTO, SaveEquipmentTypeRequest> service)
        : CrudControllerBase<EquipmentTypeDTO, SaveEquipmentTypeRequest>(service);

    [Route("api/catalogs/plant-closures")]
    public class PlantClosuresController(ICrudService<PlantClosureDTO, SavePlantClosureRequest> service)
        : CrudControllerBase<PlantClosureDTO, SavePlantClosureRequest>(service);
}