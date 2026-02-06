using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.ViewModels;
using System.Text;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class ModuleApiController : ControllerBase
    {
        private readonly IModuleApiBusiness _business;
        private readonly ILogger _logger;

        public ModuleApiController(IModuleApiBusiness business, ILogger<ModuleApiController> logger)
        {
            _business = business;
            _logger = logger;
        }

        [HttpGet("GetModuleApiItem/{id}")]
        public async Task<IActionResult> GetModuleApiItem([FromRoute] long id)
        {
            var result = await _business.GetModuleApi(id);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetModuleApi([FromRoute] long id)
        {
            var result = await _business.GetModuleApi(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet("GetModuleApis/{moduleId}")]
        public async Task<IActionResult> GetModuleApis(long moduleId)
        {
            return Ok(await _business.GetModuleApisByModuleId(moduleId, Request));
        }

        public async Task<IActionResult> GetModuleApis()
        {
            _logger.SimulatorEntityPersistence("Fetch all moduleApis");
            return Ok(await _business.GetModuleApis(Request));
        }
        [HttpGet("Names")]
        public async Task<IActionResult> GetModuleApiNames()
        {
            _logger.SimulatorEntityPersistence("Fetch all moduleApis");
            var apiResult= await _business.GetModuleApiNames(Request);
            return Ok(apiResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModuleApi([FromRoute] long id)
        {
            var result = await _business.DeleteModuleApi(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} deleted");
                return Ok(result);
            }
            else
            {
                var failedResult = result as ApiResultFailed<bool>;
                if (failedResult.FailureType == FailureType.BadRequest)
                {
                    _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} can not be deleted");
                    return BadRequest(failedResult);
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} not found");
                    return NotFound(failedResult);
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpSertModuleApi([FromBody] List<ModuleApiModels.UpSert> moduleApis)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.UpSertModuleApi(moduleApis, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"ModuleApis:[{string.Join(",", moduleApis.Select(s => s.Name))}] Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"ModuleApis:[{string.Join(",", moduleApis.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"ModuleApis:[{string.Join(",", moduleApis.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"ModuleApis:[{string.Join(",", moduleApis.Select(s => s.Name))}] could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpGet("DownloadPostman/{moduleId}")]
        public async Task<IActionResult> DownloadPostman([FromRoute] long moduleId)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.GetPostman(moduleId, Request);
                if (result.IsSuccess)
                {
                    byte[] byteArray = Encoding.UTF8.GetBytes(result.ResultData.ToJson());
                    MemoryStream stream = new MemoryStream(byteArray);
                    var moduleApi = await _business.GetModuleApi(moduleId, Request);
                    return File(stream, "application/json", $"{moduleApi.ResultData.Name}.postman_collection.json");
                }

                return NotFound(result);
            }
            _logger.SimulatorEntityPersistence($"ModuleApi With Id:[{moduleId}] could not be Updated({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }


        [HttpGet("GetTemplate/{id}")]
        public async Task<IActionResult> GetTemplate(long id)
        {
            _logger.SimulatorEntityPersistence($"Fetch all Templates with moduleApiId:{id}");
            var result = await _business.GetTemplate(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet("ExportModuleApis/{moduleId}")]
        public async Task<IActionResult> ExportModulApis([FromRoute] long moduleId)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.ExportAsync(moduleId);
                if (result.IsSuccess)
                {
                    byte[] byteArray = Encoding.UTF8.GetBytes(result.ResultData.ToJson());
                    MemoryStream stream = new MemoryStream(byteArray);
                    return File(stream, "application/json", $"moduleApisWithId:{moduleId}.json");
                }
                return NotFound(result);
            }
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("ImportModuleApi")]
        public async Task<IActionResult> ImportModuleApiFile([FromForm] IFormFile file)
        {
            if(file is not null && file.Length != 0)
            {
                string fileString = string.Empty;
                using (StreamReader streamReader = new StreamReader(file.OpenReadStream()))
                {
                    fileString = await streamReader.ReadToEndAsync();
                }
                await _business.ImportAsync(fileString,Request);
                return Ok(fileString);
            }
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}
