using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.IssuePayaRequest.Models
{
    public class SuccessResponseModel
    {
        [JsonProperty("date")]
        public string Date { get; set; }
        [JsonProperty("uiReferenceNumber")]
        public string UiReferenceNumber { get; set; }
        [JsonProperty("sourceDepositNumber")]
        public string SourceDepositNumber { get; set; }
        [JsonProperty("destinationIban")]
        public string DestinationIban { get; set; }
        [JsonProperty("transferAmount")]
        public string TransferAmount { get; set; }
        [JsonProperty("destinationBankName")]
        public string DestinationBankName { get; set; }
        [JsonProperty("remitterName")]
        public string RemitterName { get; set; }
        [JsonProperty("beneficaryName")]
        public string BeneficaryName { get; set; }
        [JsonProperty("purpose")]
        public string Purpose { get; set; }
        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }
        [JsonProperty("centralBankTransferDetailType")]
        public string CentralBankTransferDetailType { get; set; }
    }
    public class UnsuccessResponseModel
    {
        [JsonProperty("validations")]
        public Dictionary<string, List<string>> Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
