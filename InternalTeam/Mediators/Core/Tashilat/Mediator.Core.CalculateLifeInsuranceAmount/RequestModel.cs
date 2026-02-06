using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.CalculateLifeInsuranceAmount
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LoanTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Duration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LifeInsuranceCompanyCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string EconomicalSectionCode { get; set; }

        public string BreakPeriod { get; set; }
        public string SecondaryType { get; set; }
        public string Section { get; set; }
        public string InstallmentPeriod { get; set; }
        public string InstallmentCount { get; set; }
        public string GrantConditionTitle { get; set; }
        public string Currency { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BreakPeriodToMonth { get; set; }
    }
}
