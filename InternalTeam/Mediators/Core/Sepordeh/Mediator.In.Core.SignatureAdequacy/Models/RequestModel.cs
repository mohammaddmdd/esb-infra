using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SignatureAdequacy.Models
{
    public class RequestModel
    {
        public List<string> CustomerNumbers { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumberOrIban { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Amount { get; set; }
    }
}
