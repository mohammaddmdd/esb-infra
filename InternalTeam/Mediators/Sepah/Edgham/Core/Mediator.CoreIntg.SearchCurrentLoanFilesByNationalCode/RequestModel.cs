using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.CoreIntg.SearchCurrentLoanFilesByNationalCode
{
    public class RequestModel
    {

        [Description("شماره ملی/ شناسه ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string NationalCode { get; set; }

        [Description("نوع مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string CustomerType { get; set; }

    }
}
