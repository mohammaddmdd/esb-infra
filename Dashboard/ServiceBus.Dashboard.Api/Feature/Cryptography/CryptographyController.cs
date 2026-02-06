using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands;

namespace ServiceBus.Dashboard.Api.Feature.Cryptography
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CryptographyController : ControllerBase
    {
        private readonly ConectionStringDecoderEncoderDecoder _decoder;


        public CryptographyController(
            ConectionStringDecoderEncoderDecoder decoder)
        //ILogger<AccountsController> logger)
        {
            _decoder = decoder;
        }

        [HttpPost, Route("Encode")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [AllowAnonymous]
        public string Encode([FromBody] EncodeCommand command)
        {
            return _decoder.EncodePassword(command.PlainPassword, command.Key);
        }

        [HttpPost, Route("Decode")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [AllowAnonymous]
        public string Decode([FromBody] DecodeCommand command)
        {
            return _decoder.DecodeRaw(command.EncodedPassword, command.Key);
        }

    }
    
}