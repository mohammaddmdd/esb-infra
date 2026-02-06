using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
  

namespace Mediator.In.Core.AddSanction.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string BranchGroup { get; set; }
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
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApprovalRefrence { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string SanctionDuration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Duration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string SpecialSanctionNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ApprovedInstallmentCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ApprovedInstallmentPeriod { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MerchandisePrice { get; set; }
        public string FileNumber { get; set; }
      
        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CashInterestAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ReasonTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string BreakPeriod { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PreferedRate { get; set; }
        public string AssuranceTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AssuranceTypeDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string AssuranceTypePercent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ApprovedPrepayment { get; set; }
    }
}
