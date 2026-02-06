using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Cms.EnableCardPinState
{
    public class RequestModel
    {
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>2941")]
        public string CardPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PinType { get; set; }
    }
}
