using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndPodIssueDoc.Order.Models
{
    public class InputRequest
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public decimal TransferAmount { get; set; }

        public string Terminal { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(:16)=>1114")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string WorkingDate { get; set; }

        public string TraceCode { get; set; }

        public string MerchantBankId { get; set; }

        public int? BranchCode { get; set; }

        public string CurrencyCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string LocalTransactionDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string LocalTransactionTime { get; set; }

        public string TerminalTypeCode { get; set; }

        public int? BankCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(:16)=>1114")]
        public string SecondCardInfo { get; set; }

        public int? DestinationBankId { get; set; }

        public string DocumentExtraInfo { get; set; }

        public string DocumentItemExtraInfo { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        //public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDocumentItemDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDocumentItemDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransactionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransactionTypeCodes { get; set; }

        public string HashCode { get; set; }

        public decimal? UnBlockAmount { get; set; }

        public string UnBlockDescription { get; set; }

        public string CustomSmsText { get; set; }


    }
}
