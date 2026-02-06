using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Simulator.Shared.Models.ViewModels;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class AreaController : ControllerBase
    {
        private readonly IAreaBusiness _business;
        private readonly ILogger _logger;
        public AreaController(IAreaBusiness business, ILogger<AreaController> logger)
        {
            _business = business;
            _logger = logger;
        }

        [HttpGet("GetArea/{id}")]
        public async Task<IActionResult> GetArea([FromRoute] long id)
        {
            var role = Request.GetClaimUserRole();
            var areaId = Request.GetClaimUserArea();
            var result = await _business.GetArea(id, role, areaId);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Area with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Area with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAreas()
        {
            _logger.SimulatorEntityPersistence("Fetch all Areas");
            return Ok(await _business.GetAreas(Request));
        }
        [HttpGet("GetAreaList")]
        public async Task<IActionResult> GetAreaList()
        {
            _logger.SimulatorEntityPersistence("Fetch all Areas");
            return Ok(await _business.GetAreaList(Request));
        }

        [HttpGet("GetAreasById/{id}")]
        public async Task<IActionResult> GetAreasById(long id)
        {
            var role = Request.GetClaimUserRole();
            var areaId = Request.GetClaimUserArea();
            _logger.SimulatorEntityPersistence("Fetch all Areas");
            return Ok(await _business.GetAreas(id, role, areaId));
        }
        [HttpPost]
        public async Task<IActionResult> UpSertArea([FromBody] List<AreaModels.UpSert> Areas)
        {
            if (ModelState.IsValid)
            {
                var username = Request.GetClaimUsername();
                var areaId = Request.GetClaimUserArea();
                var role = Request.GetClaimUserRole();
                var result = await _business.UpSertArea(Areas, username, areaId, role);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Areas:[{string.Join(",", Areas.Select(s => s.Name))}] Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Areas:[{string.Join(",", Areas.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"Areas:[{string.Join(",", Areas.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Areas:[{string.Join(",", Areas.Select(s => s.Name))}] could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}
