using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sepam.InquiryEtebarAsnadeiInSepam
{
    class RequestModel
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string EtebarAsnadeiCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long NationalId { get; set; }
    }
}
