using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models;
using Simulator.Shared.Enums;
using System.Linq;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class TemplateController : ControllerBase
    {
        private readonly ITemplateBusiness _business;
        private readonly ILogger _logger;

        public TemplateController(ITemplateBusiness business, ILogger<TemplateController> logger)
        {
            _business = business;
            _logger = logger;
        }

        [HttpGet("GetByModuleApiId/{moduleId}")]
        public async Task<IActionResult> GetByModuleApiId(long moduleId)
        {
            _logger.SimulatorEntityPersistence($"Fetch all Templates with moduleApiId:{moduleId}");
            var result = await _business.GetTemplate(moduleId, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{moduleId} found");
                return Ok(result);
            }
            else
            {
                _logger.SimulatorEntityPersistence($"ModuleApi with ID:{moduleId} not found");
                return NotFound(result);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var result = await _business.GetTemplates(Request);
            if (result.IsSuccess)
                return Ok(result);
            else
                return NotFound(result);

        }

        [HttpPost]
        public async Task<IActionResult> UpSertArea([FromBody] TemplateViewModels.UpSert template)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.UpSert(template, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Template:{template.Name} Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Template:{template.Name} could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"Template:{template.Name} could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Template:{template.Name} could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}
