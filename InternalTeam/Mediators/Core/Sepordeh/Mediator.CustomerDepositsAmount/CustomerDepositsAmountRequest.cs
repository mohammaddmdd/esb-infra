using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Xml.Serialization;

namespace Mediator.CustomerDepositsAmount
{
    public class CustomerDepositsAmountRequest
    {
        [Description("شماره حساب ")]
        [JsonProperty(Required = Required.Always, PropertyName = "accountNumber")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountNumber { get; set; }
    }
}
