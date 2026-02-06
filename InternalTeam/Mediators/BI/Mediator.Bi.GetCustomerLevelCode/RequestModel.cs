using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Bi.GetCustomerLevelCode
{
    public class RequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1038")]
        public string ServiceCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CustomerNumber { get; set; }
    }
}
