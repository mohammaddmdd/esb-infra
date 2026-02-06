using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.IranNara.InvalidateBlankChequesOfBranch
{
    class RequestModel
    {
        [Description("کد شعبه متولی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        [Description("چک ها")]
        [JsonProperty(Required = Required.Always)]
        public List<ChequeSheet> ChequeSheet { get; set; }

    }  
    public class ChequeSheet
    {
        [Description("سری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Seri { get; set; }

        [Description("سریال")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Serial { get; set; }
    }   
}
