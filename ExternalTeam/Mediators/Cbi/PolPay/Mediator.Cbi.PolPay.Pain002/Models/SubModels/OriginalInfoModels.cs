using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Cbi.PolPay.Pain002.Models.SubModels
{
    public class OriginalInfo
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string OriginalMessageIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string OriginalMessageNameId { get; set; }
        
        public string OriginalCreateDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string Status { get; set; }

        public string ReasonCode { get; set; }

        public string ReasonDescription { get; set; }
    }
}
