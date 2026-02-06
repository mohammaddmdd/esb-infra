using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.ValidationArmedForcesPlans.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PlanCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CustomerNumber { get; set; }

        public int? PercentScore { get; set; }

        public int? WaitingTerm { get; set; }

        public string LoanType { get; set; }

        public string LoanAmount { get; set; }

        public string LoanRate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string ReturnTerm { get; set; }

        public string DepositNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string ToDate { get; set; }
    }
}
