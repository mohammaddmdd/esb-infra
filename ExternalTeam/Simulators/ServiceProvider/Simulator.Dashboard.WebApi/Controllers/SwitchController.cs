using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using Simulator.Shared.Extensions;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.Options;
using ServiceBus.ApiGateway.Core.Business;
using Simulator.Shared.Models.EncryptionModels;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class SwitchController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly ISwitchTripleDesCryptography _switchTripleDesCryptography;

        public SwitchController(ILogger<SwitchController> logger, ISwitchTripleDesCryptography switchTripleDesCryptography)
        {
            _logger = logger;
            _switchTripleDesCryptography = switchTripleDesCryptography;
        }

        [HttpPost("SwitchEncryptRequest")]
        public IActionResult EncryptRequest([FromBody] SwitchInputRequest input)
        {
            if (ModelState.IsValid)
            {
                var body = JsonConvert.SerializeObject(input.SwitchData);
                byte[] data = Encoding.UTF8.GetBytes(body);
                var encode = _switchTripleDesCryptography.Encrypt(data);
                var hexString = Cryptography.ByteArrayToHexString(encode);
                return Ok(hexString);
            }
            return BadRequest("Data Is Not Valid.");
        }

        [HttpPost("SwitchDecryptRequest")]
        public IActionResult DecryptRequest([FromBody] SwitchDecryptedData switchDecryptedData)
        {
            if (switchDecryptedData is null)
                return BadRequest("MessageForEncryptedIsNull");

            var dataToDecrypt = switchDecryptedData.DataToDecrypt.RemoveExtraCharacter();
            var body = Cryptography.HexStringToByteArray(dataToDecrypt);
            var decryptMessage = _switchTripleDesCryptography.Decrypt(body);
            if (decryptMessage == null)
                return BadRequest("ProblemInDecryptMessage");

            return Ok(decryptMessage);
        }
    }
}
