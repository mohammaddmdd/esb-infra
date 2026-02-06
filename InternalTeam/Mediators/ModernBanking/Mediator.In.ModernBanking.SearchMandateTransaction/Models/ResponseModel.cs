using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.SearchMandateTransaction.Models
{
    public class ResponseModel
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }
       
        [JsonProperty("campaignUniqueNumber")]
        public string CampaignUniqueNumber { get; set; }

        [JsonProperty("campaignName")]
        public string CampaignName { get; set; }

        [JsonProperty("mandateUniqueNumber")]
        public string MandateUniqueNumber { get; set; }

        [JsonProperty("mandateDepositNumber")]
        public string MandateDepositNumber { get; set; }

        [JsonProperty("destinationDepositNumber")]
        public string DestinationDepositNumber { get; set; }

        [JsonProperty("transferBillNumber")]
        public string TransferBillNumber { get; set; }

        [JsonProperty("customerIdentificationNumber")]
        public string CustomerIdentificationNumber { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("customerMobileNumber")]
        public string CustomerMobileNumber { get; set; }

        [JsonProperty("organizationUniqueNumber")]
        public string OrganizationUniqueNumber { get; set; }

        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("commissionAmount")]
        public string CommissionAmount { get; set; }

        [JsonProperty("transactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("documentNumber")]
        public string DocumentNumber { get; set; }

        [JsonProperty("transactionStatus")]
        public string TransactionStatus { get; set; }
    }

    public class ErrorResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("errors")]
        public Errors Errors { get; set; }
    }

    public class Errors
    {
        public string[] MandateUniqueNumber { get; set; }
        public string[] UniqueNumber { get; set; }
        public string[] TransferBillNumber { get; set; }
        public string[] CustomerIdentificationNumber { get; set; }
        public string[] CustomerNumber { get; set; }
        public string[] CampaignUniqueNumber { get; set; }
        public string[] OrganizationUniqueNumber { get; set; }
        public string[] Amount { get; set; }
        public string[] TransactionStatus { get; set; }
        public string[] PageNumber { get; set; }
        public string[] PageSize { get; set; }
        public string[] MobileNumber { get; set; }
        public string[] SourceDepositNumber { get; set; }
        public string[] DestinationDepositNumber { get; set; }
    }
}