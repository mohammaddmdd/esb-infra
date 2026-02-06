using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.CoreIntg.ReceiveInstallmentByGrantDepositNumber
{
    public class RequestModel
    {

        [Description("شماره قرارداد/ شماره تسهیلات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string FileNumber { get; set; }

        [Description("مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string UID { get; set; }
        public string GlEntity { get; set; }
        public string Type { get; set; }

    }
}
