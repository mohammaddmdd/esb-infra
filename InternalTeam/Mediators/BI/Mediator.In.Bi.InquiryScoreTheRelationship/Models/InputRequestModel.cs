using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.InquiryScoreTheRelationship.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string RequestCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYYMMDD)")]
        public string FromDateSrc { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYYMMDD)")]
        public string ToDateSrc { get; set; }

        public string SrcDepositNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYYMMDD)")]
        public string FromDateDest { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYYMMDD)")]
        public string ToDateDest { get; set; }

        public string DestDepositNumber { get; set; }

        public string CurrencyType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountRate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PreferedAmountRate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ReturnType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LoanAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ReturnTerm { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string InstallmentAmount { get; set; }

        public string LoanTypeCode { get; set; }

        public string EconomicalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BaseDateYear { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerType { get; set; }

        public string PrevFineAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RuleId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RuleConditionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BaseAVGAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CalcForBlockedAmount { get; set; }

        public string BranchGroup { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYYMMDD)")]
        public string PreDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CancelUsageId { get; set; }
        public string Iban { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ReturnTermRule { get; set; }

    }
}