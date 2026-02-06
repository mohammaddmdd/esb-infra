using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels
{
    public class InputRequest
    {
        /// <summary>کد شهر مبدا سفارش</summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceCity { get; set; }


        /// <summary>کد شهر مقصد سفارش</summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationCity { get; set; }


        /// <summary>بسته های سفارش</summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputRequestParcel> Parcels { get; set; }
    }
}
