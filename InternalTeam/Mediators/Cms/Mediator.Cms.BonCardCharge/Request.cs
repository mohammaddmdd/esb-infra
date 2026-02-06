using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Cms.BonCardCharge
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]

        public string CustomerNumber { get; set; }

        public string OrganizationId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> CardNumbers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> Amounts { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        public long? RoutingAccountId { get; set; }
        public string OrganizationCode { get; set; }
        public string RoutingAccountNumber { get; set; }
        public string PayFeeAccountNumber { get; set; }
        public int? FeePayType { get; set; }
    }
}
