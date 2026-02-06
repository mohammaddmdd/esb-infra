using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Simulator.Shared.Helpers;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.Options;
using Simulator.Shared.Models.EncryptionModels;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class HarimController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly HarimPostmanOptions _postmanOptions;
        private readonly HarimToolOptions _toolOptions;
        private readonly IHarimBusiness _business;

        public HarimController(IHarimBusiness business, ILogger<HarimController> logger, HarimPostmanOptions postmanOptions, HarimToolOptions toolOptions)
        {
            _logger = logger;
            _business = business;
            _toolOptions = toolOptions;
            _postmanOptions = postmanOptions;
        }

        [HttpPost("CreateHarimRequest")]
        public async Task<IActionResult> CreateHarimRequest([FromBody] HarimRequest harimRequest)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.GenerateHarimIssuerData(harimRequest, _postmanOptions,_toolOptions, _logger);
                if (result.IsSuccess)
                {
                    var harimPostman = PostmanGenerator.Generate(result.ResultData, harimRequest, _postmanOptions);
                    result.ResultData.PostmanData = harimPostman.ToJson();
                    return Ok(result.ResultData);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<HarimSignEncResult>;
                    return BadRequest(failedResult);
                }
            }

            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("GenerateHarimRequest")]
        public async Task<IActionResult> GenerateHarimRequest([FromBody] HarimRequestGeneration model)
        {
            if (ModelState.IsValid)
            {
                var harimRequest = HarimRequest.Map(model);
                var result = await _business.GenerateHarimIssuerData(harimRequest, _postmanOptions, _toolOptions, _logger);
                if (result.IsSuccess)
                {
                    var harimSignEnc = HarimSignEncResult.Create(result.ResultData);
                    HttpContext.Response.Headers.Add("Signature", harimSignEnc.Signature);
                    HttpContext.Response.Headers.Add("SignedHeaders", harimSignEnc.SignedHeaders);
                    HttpContext.Response.Headers.Add("AuthorizationHeader", harimSignEnc.AuthorizationHeader);
                    return Ok(JObject.Parse(result.ResultData.Body));
                }
                else
                {
                    var failedResult = result as ApiResultFailed<HarimSignEncResult>;
                    return BadRequest(failedResult);
                }
            }
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("DownloadHarimRequest")]
        public IActionResult DownloadHarimRequest([FromBody] string postmanData)
        {
            var byteArray = postmanData.ConvertToBytes();
            MemoryStream stream = new MemoryStream(byteArray);
            return File(stream, "application/json", "harim.postman_collection.json");
        }

    }
}
