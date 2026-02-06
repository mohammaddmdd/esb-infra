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
using System.IO;
using Newtonsoft.Json;
using System.Text;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    //[Authorize()]
    public class ScenarioController : ControllerBase
    {
        private readonly IScenarioBusiness _business;
        private readonly ILogger _logger;

        public ScenarioController(IScenarioBusiness business, ILogger<ScenarioController> logger)
        {
            _business = business;
            _logger = logger;
        }

        [HttpGet("GetScenarioItem/{id}")]
        public async Task<IActionResult> GetScenarioItem([FromRoute] long id)
        {
            var result = await _business.GetScenario(id);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Scenario with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Scenario with ID:{id} not found");
                return NotFound(result);
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetScenario([FromRoute] long id)
        {
            var result = await _business.GetScenario(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Scenario with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Scenario with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet("GetScenarios/{moduleApiId}")]
        public async Task<IActionResult> GetScenarios(long moduleApiId)
        {
            _logger.SimulatorEntityPersistence($"Fetch all Scenarios with moduleApiId:{moduleApiId}");
            return Ok(await _business.GetScenariosByModuleApiId(moduleApiId, Request));
        }

        [HttpGet("GetCondition/{id}")]
        public async Task<IActionResult> GetScenarioCondition([FromRoute] int id)
        {
            var result = await _business.GetScenarioCondition(id, Request);
            if (result.IsSuccess)
                return Ok(result);
            else
                return NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetScenarios()
        {
            _logger.SimulatorEntityPersistence($"Fetch all Scenarios");
            return Ok(await _business.GetScenarios());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScenario([FromRoute] long id)
        {
            var result = await _business.DeleteScenario(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Scenario with ID:{id} deleted");
                return Ok(result);
            }
            else
            {
                var failedResult = result as ApiResultFailed<bool>;
                if (failedResult.FailureType == FailureType.BadRequest)
                {
                    _logger.SimulatorEntityPersistence($"Scenario with ID:{id} can not be deleted({failedResult.Message})");
                    return BadRequest(failedResult);
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"Scenario with ID:{id} not found");
                    return NotFound(failedResult);
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpSertScenario([FromBody] List<ScenarioModels.UpSert> scenarios)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _business.UpSertScenario(scenarios, Request);
                    if (result.IsSuccess)
                    {
                        _logger.SimulatorEntityPersistence($"Scenarios:[{string.Join(",", scenarios.Select(s => s.Name))}] Inserted");
                        return Ok(result);
                    }
                    else
                    {
                        var failedResult = result as ApiResultFailed<bool>;
                        if (failedResult.FailureType == FailureType.BadRequest)
                        {
                            _logger.SimulatorEntityPersistence($"Scenarios:[{string.Join(",", scenarios.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                            return BadRequest(failedResult);
                        }
                        else
                        {
                            _logger.SimulatorEntityPersistence($"Scenarios:[{string.Join(",", scenarios.Select(s => s.Name))}] could not be Inserted({failedResult.Message})");
                            return NotFound(failedResult);
                        }
                    }
                }
                _logger.SimulatorEntityPersistence($"Scenarios:[{string.Join(",", scenarios.Select(s => s.Name))}] could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
                return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        [HttpGet("Export/{scenarioId}")]
        public async Task<IActionResult> UpdateScenarioPostman([FromRoute] long scenarioId)
        {
            if (ModelState.IsValid)
            {

                var result = await _business.UpdateScenarioPostman(scenarioId, Request);
                if (result.IsSuccess)
                {
                    byte[] byteArray = Encoding.UTF8.GetBytes(result.ResultData.Postman);
                    MemoryStream stream = new MemoryStream(byteArray);
                    var scenario = await _business.GetScenario(scenarioId, Request);
                    return File(stream, "application/json", $"{scenario.ResultData.ModuleApiName}-{scenario.ResultData.Name}.postman_collection.json");
                }

                return NotFound(result as ApiResultFailed<ScenarioModels.Index>);
            }
            _logger.SimulatorEntityPersistence($"Scenario With Id:[{scenarioId}] could not be Updated({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
        //[HttpGet("Export/{scenarioId}")]
        //public async Task<IActionResult> UpdateScenarioPostman([FromRoute] long scenarioId)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var result = await _business.UpdateScenarioPostman(scenarioId);
        //        if (result.IsSuccess)
        //        {
        //            byte[] byteArray = Encoding.UTF8.GetBytes(result.ResultData.Postman);
        //            MemoryStream stream = new MemoryStream(byteArray);
        //            var scenario = await _business.GetScenario(scenarioId);
        //            return File(stream, "application/json", $"{scenario.ResultData.ModuleApiName}-{scenario.ResultData.Name}.postman_collection.json");
        //        }

        //        return NotFound(result as ApiResultFailed<ScenarioModels.Index>);
        //    }
        //    _logger.SimulatorEntityPersistence($"Scenario With Id:[{scenarioId}] could not be Updated({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
        //    return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        //}
    }
}
