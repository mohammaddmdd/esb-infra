using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.SendTashilatVasighe
{
    public class SendTashilatVasigheRequest
    {
        public SendTashilatVasighe sendTashilatVasighe { get; set; }
    }

    public class SendTashilatVasighe
    {
        public Vasighe vasighe { get; set; }
    }

    public class Vasighe
    {
        [JsonProperty(Required = Required.Always)]
        [Description("مبلغ وثيقه")]
        public string Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("ترتيب")]
        public string Priority { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره پيگيری")]
        public string RequestNum { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد وثيقه")]
        public string Type { get; set; }
    }
}
