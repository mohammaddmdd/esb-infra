using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.ViewModels;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class ApiKeyController : ControllerBase
    {
        private readonly IApiKeyBusiness _business;
        private readonly ILogger _logger;
        public ApiKeyController(IApiKeyBusiness business, ILogger<ApiKeyController> logger)
        {
            _business = business;
            _logger = logger;
        }

        [HttpGet("GetApiKey/{id}")]
        public async Task<IActionResult> GetApiKey([FromRoute] long id)
        {
            var role = Request.GetClaimUserRole();
            if (role == Role.User)
            {

                _logger.SimulatorEntityPersistence($"Not access!.");
                return Forbid();
            }
            var areaId = Request.GetClaimUserArea();
            var result = await _business.GetApiKey(id, role, areaId);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"ApiKey with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"ApiKey with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetApiKeys()
        {
            _logger.SimulatorEntityPersistence("Fetch all ApiKeys");
            return Ok(await _business.GetApiKeys(Request));
        }

        [HttpGet("GetApiKeysByAreaId/{areaId}")]
        public async Task<IActionResult> GetApiKeysByAreaId(int areaId)
        {
            var role = Request.GetClaimUserRole();
            if (role == Role.User)
            {
                _logger.SimulatorEntityPersistence($"Not access!.");
                return Forbid();
            }
            _logger.SimulatorEntityPersistence("Fetch all ApiKeys");
            return Ok(await _business.GetApiKeysByAreaId(areaId,Request));
        }

        [HttpGet("GetApiKeysById/{id}")]
        public async Task<IActionResult> GetApiKeysById(long id)
        {
            var role = Request.GetClaimUserRole();
            var areaId = Request.GetClaimUserArea();
            _logger.SimulatorEntityPersistence("Fetch all ApiKeys");
            return Ok(await _business.GetApiKeys(id, role, areaId));
        }
        [HttpPost]
        public async Task<IActionResult> UpSertApiKey([FromBody] List<ApiKeyModels.UpSert> ApiKeys)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.UpSertApiKey(ApiKeys);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"ApiKeys:[{string.Join(",", ApiKeys.Select(s => s.Value))}] Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"ApiKeys:[{string.Join(",", ApiKeys.Select(s => s.Value))}] could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"ApiKeys:[{string.Join(",", ApiKeys.Select(s => s.Value))}] could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"ApiKeys:[{string.Join(",", ApiKeys.Select(s => s.Value))}] could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModule([FromRoute] long id)
        {
            var result = await _business.DeleteApiKey(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"apiKey with ID:{id} deleted");
                return Ok(result);
            }
            else
            {
                var failedResult = result as ApiResultFailed<bool>;
                if (failedResult.FailureType == FailureType.BadRequest)
                {
                    _logger.SimulatorEntityPersistence($"apiKey with ID:{id} can not be deleted({failedResult.Message})");
                    return BadRequest(failedResult);
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"apiKey with ID:{id} not found");
                    return NotFound(failedResult);
                }
            }
        }

    }
}
