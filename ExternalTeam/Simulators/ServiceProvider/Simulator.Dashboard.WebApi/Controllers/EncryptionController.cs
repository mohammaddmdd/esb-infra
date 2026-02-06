using Microsoft.AspNetCore.Mvc;
using Simulator.Shared.Helpers;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.Options;
using Newtonsoft.Json;
using System.Text;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class EncryptionController : ControllerBase
    {
        private readonly SiaghToolOptions _toolOptions;

        public EncryptionController(SiaghToolOptions toolOptions)
        {
            _toolOptions = toolOptions;
        }

        [HttpPost("SiaghEncryptRequest")]
        public IActionResult EncryptRequest([FromBody] SiaghInputRequest input)
        {
            if (ModelState.IsValid)
            {
                var publicKey = !string.IsNullOrWhiteSpace(input.PublicKey) ? input.PublicKey : _toolOptions.PublicKey;
                var privateKey = !string.IsNullOrWhiteSpace(input.PrivateKey) ? input.PrivateKey : _toolOptions.PrivateKey;
                var signMessage = SiaghEncryptionHelper.SignMessage(input.SiaghData, privateKey);
                var encMessage = SiaghEncryptionHelper.EncryptMessage(signMessage,publicKey);
                return Ok(encMessage);
            }
            return BadRequest("Data Is Not Valid.");
        }


        [HttpPost("SiaghDecryptRequest")]
        public IActionResult DecryptRequest([FromBody] SiaghDecryptedData siaghDecryptedData)
        {
            if (siaghDecryptedData is null)
                return BadRequest("MessageForEncryptedIsNull");

            var publicKey = !string.IsNullOrWhiteSpace(siaghDecryptedData.PublicKey) ? siaghDecryptedData.PublicKey : _toolOptions.PublicKey;
            var privateKey = !string.IsNullOrWhiteSpace(siaghDecryptedData.PrivateKey) ? siaghDecryptedData.PrivateKey : _toolOptions.PrivateKey;
           
            var transferMessage = TransferMessage.Set(siaghDecryptedData.EncryptedData);
            var decryptMessage = SiaghEncryptionHelper.DecryptMessage(transferMessage, privateKey);
            if (decryptMessage == null)
                return BadRequest("ProblemInDecryptMessage");

            var VerifySignature = SiaghEncryptionHelper.VerifySignMessage(transferMessage, decryptMessage, publicKey);
            if (!VerifySignature)
                return BadRequest("InvalidSignature");

			return Ok(JsonConvert.DeserializeObject(Encoding.UTF8.GetString(decryptMessage.OriginalMessage)));
        }

    }
}
