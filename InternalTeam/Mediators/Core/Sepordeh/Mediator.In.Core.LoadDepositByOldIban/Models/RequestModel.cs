using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.LoadDepositByOldIban.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Iban { get; set; }
    }
}
