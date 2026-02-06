using Newtonsoft.Json;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Edgham.TosanAuthenticate.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Username { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Password { get; set; }

        public long Subsystem { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BankCode { get; set; }


        internal void Validate(Dictionary<string, string> mappings)
        {
            if (!mappings.Any(i => i.Value.Contains(BankCode)))
                throw new MediatorException("InvalidBankCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 1150, ParamName = "BankCode", ParamPath = "BankCode" } });           
        }
    }
}
