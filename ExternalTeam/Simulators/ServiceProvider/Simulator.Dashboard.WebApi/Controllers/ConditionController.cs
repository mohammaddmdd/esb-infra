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

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class ConditionController : ControllerBase
    {
        private readonly IConditionBusiness _business;
        private readonly ILogger _logger;

        public ConditionController(IConditionBusiness conditionBusiness, ILogger<ConditionController> logger)
        {
            _business = conditionBusiness;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCondition([FromRoute] long id)
        {
            var result = await _business.GetCondition(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Condition with ID:{id} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Condition with ID:{id} not found");
                return NotFound(result);
            }
        }

        [HttpGet("GetConditions/{scenarioId}")]
        public async Task<IActionResult> GetConditions(long scenarioId)
        {
            _logger.SimulatorEntityPersistence($"Fetch all Conditions with scenarioId:{scenarioId}");
            return Ok(await _business.GetConditionsByScenarioId(scenarioId, Request));
        }

        [HttpGet]
        public async Task<IActionResult> GetConditions()
        {
            _logger.SimulatorEntityPersistence("Fetch all Conditions");
            return Ok(await _business.GetConditions());
        }

        [HttpDelete("DeleteCondition/{scenario}")]
        public async Task<IActionResult> DeleteCondition([FromRoute] int scenario)
        {

            var result = await _business.DeleteCondition(scenario, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"Conditions with ScenarioID:{scenario} deleted");
                return Ok(result);
            }
            else
            {
                var failedResult = result as ApiResultFailed<bool>;
                if (failedResult.FailureType == FailureType.BadRequest)
                {
                    _logger.SimulatorEntityPersistence($"Conditions with ScenarioID:{scenario} can not be deleted({failedResult.Message})");
                    return BadRequest(failedResult);
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"Conditions with ScenarioID:{scenario} not found");
                    return NotFound(failedResult);
                }
            }
        }
        [HttpPost]
        public async Task<IActionResult> InsertCondition([FromBody] List<ConditionModels.DTO> dtoConditions)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.InsertCondition(dtoConditions, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Conditions Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    _logger.SimulatorEntityPersistence($"Conditions could not be Inserted({failedResult.Message})");

                    if (failedResult.FailureType == FailureType.BadRequest)
                        return BadRequest(failedResult);
                    else
                        return NotFound(failedResult);
                }
            }
            _logger.SimulatorEntityPersistence($"Conditions could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}
