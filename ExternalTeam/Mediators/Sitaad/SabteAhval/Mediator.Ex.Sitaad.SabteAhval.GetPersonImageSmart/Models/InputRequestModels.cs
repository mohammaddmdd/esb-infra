using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064;Length(10:10)=>1114;")]
        public string NationalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardSerial { get; set; }

        internal void Validate()
        {
            if (NationalId.Contains('-') || NationalId.Contains(' '))
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, new ErrorItem() { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(NationalId), ParamPath = nameof(NationalId) });
        }
    }
}
