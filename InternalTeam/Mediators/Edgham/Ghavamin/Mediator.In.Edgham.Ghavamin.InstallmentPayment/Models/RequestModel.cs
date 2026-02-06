using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment.Models
{
    public class RequestModel: CoreEdghamRequest
    {
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ContractNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Amount { get; set; }
    }

}
