using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.GetEstelamAsli
{
    public class GetEstelamAsliRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("شناسه استعلام")]
        public string EstlmId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("نوع متقاضي")]
        public string CstmrType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره ملي شخص حقيقي/ شناسه ملي شخص حقوقي/ شناسه اتباع بيگانه (فيدا)")]
        public string CstmrShenase { get; set; }
        public string CstmrName { get; set; }
        public string CstmrLName { get; set; }

    }
}
