using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.IntlMig.CustomerDepositsInfo
{
    public class RequestModel
    {
        [Description("شماره حساب")]
        [JsonProperty(Required = Required.Always, PropertyName = "depositNumber")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }
    }
}
