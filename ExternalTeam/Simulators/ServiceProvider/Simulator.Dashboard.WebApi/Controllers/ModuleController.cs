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
    public class ModuleController : ControllerBase
    {
        private readonly IModuleBusiness _business;
        private readonly ILogger _logger;
        public ModuleController(IModuleBusiness business, ILogger<ModuleController> logger)
        {
            _business = business;
            _logger = logger;
        }

        [HttpGet("GetModule/{id}")]
        public async Task<IActionResult> GetModule([FromRoute] long id)
        {
            var result = await _business.GetModule(id);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Module with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Module with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet("GetModuleItem/{id}")]
        public async Task<IActionResult> GetModuleItem([FromRoute] long id)
        {
            var result = await _business.GetModule(id);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Module with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Module with ID:{id} not found");
                return NotFound(result);
            }
        }
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetModulesByUserId([FromRoute] long userId)
        {
            var result = await _business.GetModulesByUserId(userId);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Modules with userId:{userId} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Modules with userId:{userId} not found");
                return NotFound(result);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetModules()
        {
            _logger.SimulatorEntityPersistence("Fetch all modules");
            return Ok(await _business.GetModules(Request));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModule([FromRoute] long id)
        {
            var result = await _business.DeleteModule(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Module with ID:{id} deleted");
                return Ok(result);
            }
            else
            {
                var failedResult = result as ApiResultFailed<bool>;
                if (failedResult.FailureType == FailureType.BadRequest)
                {
                    _logger.SimulatorEntityPersistence($"Module with ID:{id} can not be deleted({failedResult.Message})");
                    return BadRequest(failedResult);
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"Module with ID:{id} not found");
                    return NotFound(failedResult);
                }
            }
        }

        [HttpPost("SimulateESB")]
        public async Task<IActionResult> SimulateESBBasedOnPath([FromBody] ModuleModels.URL simulate)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.SimulateESB(simulate.Path, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Path:{simulate} Simulated");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Path:{simulate} CouldNotBeSimulated");
                        return BadRequest(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Path:{simulate.Path} could not be simulated({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("InquirySimulateEsb")]
        public async Task<IActionResult> InquirySimulateESBBasedOnPath([FromBody] ModuleModels.URL simulate)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.InquirySimulateEsb(simulate.Path, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Path:{simulate} Simulation inquired");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Path:{simulate} CouldNotBeInquired");
                        return BadRequest(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Path:{simulate.Path} could not be inquired({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("SimulateThirdParty")]
        public async Task<IActionResult> SimulateThirdPartyBasedOnPath([FromBody] ModuleModels.URL simulate)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.SimulateThirdParty(simulate.Path, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Path:{simulate} Simulated");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Path:{simulate} CouldNotBeSimulated");
                        return BadRequest(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Path:{simulate.Path} could not be simulated({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("InquirySimulateThirdParty")]
        public async Task<IActionResult> InquirySimulateThirdPartyBasedOnPath([FromBody] ModuleModels.URL simulate)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.InquirySimulateThirdParty(simulate.Path, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Path:{simulate} Simulation inquired");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Path:{simulate} CouldNotBeInquired");
                        return BadRequest(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Path:{simulate.Path} could not be inquired({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost]
        public async Task<IActionResult> UpSertModule([FromBody] List<ModuleModels.UpSert> modules)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.UpSertModule(modules, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Modules:[{string.Join(",", modules.Select(s => s.Name))}] Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Modules:[{string.Join(",", modules.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"Modules:[{string.Join(",", modules.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Modules:[{string.Join(",", modules.Select(s => s.Name))}] could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}
