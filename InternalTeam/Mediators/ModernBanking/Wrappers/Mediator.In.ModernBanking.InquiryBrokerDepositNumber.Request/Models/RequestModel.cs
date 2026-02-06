using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Request.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Iban { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int BrokerId { get; set; }
    }
}
