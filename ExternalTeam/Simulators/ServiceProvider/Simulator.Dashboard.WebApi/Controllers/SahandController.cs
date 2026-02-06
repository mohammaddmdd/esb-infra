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
using System.Text.RegularExpressions;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class SahandController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly SahandPostmanOptions _postmanOptions;
        private readonly SahandToolOptions _toolOptions;
        private readonly ISahandBusiness _business;

        public SahandController(ISahandBusiness business, ILogger<SahandController> logger, SahandPostmanOptions postmanOptions, SahandToolOptions toolOptions)
        {
            _logger = logger;
            _business = business;
            _toolOptions = toolOptions;
            _postmanOptions = postmanOptions;
        }

        [HttpPost("CreateRequest")]
        public async Task<IActionResult> CreateSahandRequest([FromBody] SahandRequest SahandRequest)
        {
            if (ModelState.IsValid)
            {
                var result = await _business.GenerateIssuerData(SahandRequest, _toolOptions, _logger);
                if (result.IsSuccess)
                {
                    var sahandPostman = PostmanGenerator.Generate(result.ResultData, SahandRequest, _postmanOptions);
                    result.ResultData.PostmanData = sahandPostman.ToSafeJson();
                    return Ok(result.ResultData);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<SahandSignEncResult>;
                    return BadRequest(failedResult);
                }
            }

            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("GenerateRequest")]
        public async Task<IActionResult> GenerateRequest([FromBody] SahandRequestGeneration model)
        {
            if (ModelState.IsValid)
            {
                var sahandRequest = SahandRequest.Map(model);
                var result = await _business.GenerateIssuerData(sahandRequest, _toolOptions, _logger);
                if (result.IsSuccess)
                {
                    var SahandSignEnc = SahandSignEncResult.Create(result.ResultData);
                    HttpContext.Response.Headers.Add("Signature", SahandSignEnc.Signature);
                    HttpContext.Response.Headers.Add("SignedHeaders", SahandSignEnc.SignedHeaders);
                    HttpContext.Response.Headers.Add("AuthorizationHeader", SahandSignEnc.AuthorizationHeader);
                    //var bodyObject= JObject.Parse(result.ResultData.Body);
                    var body = result.ResultData.Body;
                    return Ok(Regex.Replace(body, @"\s+", string.Empty));
                }
                else
                {
                    var failedResult = result as ApiResultFailed<SahandSignEncResult>;
                    return BadRequest(failedResult);
                }
            }
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("DownloadRequest")]
        public IActionResult DownloadSahandRequest([FromBody] string postmanData)
        {
            var byteArray = postmanData.ConvertToBytes();
            MemoryStream stream = new MemoryStream(byteArray);
            return File(stream, "application/json", "Sahand.postman_collection.json");
        }

    }
}
