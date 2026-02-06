using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.GetEstelamCstmrRqNo
{
    public class GetEstelamCstmrRqNoRequest
    {
        public string EstlmId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نوع متقاضي")]
        public string CstmrType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شناسه ملي")]
        public string CstmrShenase { get; set; }
        public string CstmrName { get; set; }
        public string CstmrLName { get; set; }

    }
}
