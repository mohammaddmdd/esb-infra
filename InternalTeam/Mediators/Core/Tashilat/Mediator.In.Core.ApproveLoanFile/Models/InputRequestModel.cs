using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ApproveLoanFile.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LoanTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string RequestedAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ApprovalInstallmentCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ApprovalInstallmentPeriod { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EconomicalSectionCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UseType { get; set; }

        public string ExceptionCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string GovCommitmentFromInterest { get; set; }

        public string LoanDenotation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RequestNoIndex { get; set; }

        public string RequestNoYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SubEconomicalSectionCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SpecialInterest { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PractitionerCount { get; set; }

        public string InquiryNumber { get; set; }

        public string ConsumptionPlaceCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")] 
        public string BranchGroup { get; set; }
    }
}