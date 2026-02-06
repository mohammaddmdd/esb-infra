using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.CoreIntg.PrintAccountBalanceCertificateByReferenceNumber
{
    public class PrintAccountBalanceCertificateByReferenceNumber
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("شماره ارجاع")]
        public string ReferenceNumber { get; set; }

    }
}