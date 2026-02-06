using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelIssueDocument.Models
{
    public class InputRequest
    {
        public string TransactionNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public decimal Amount { get; set; }

        public string Terminal { get; set; }

        public string CardNumber { get; set; }

        public string WorkingDate { get; set; }

        public string MerchantBankId { get; set; }

        public int? BranchCode { get; set; }

        public string SourceDepositNumber { get; set; }

        public string LocalTransactionDate { get; set; }

        public string LocalTransactionTime { get; set; }

        public string Description { get; set; }

        public string SourceDocumentItemDescription { get; set; }

        public string DestinationDocumentItemDescription { get; set; }

        public int TransactionTypeCodes { get; set; }

        public string DestinationDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTransactionId { get; set; }



    }
}
