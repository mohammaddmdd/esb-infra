using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.InquiryArmedForcesPlansScore.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1038")]
        public string PlanCode { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CustomerNumber { get; set; }
        public int? PercentScore { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }
    }
}
