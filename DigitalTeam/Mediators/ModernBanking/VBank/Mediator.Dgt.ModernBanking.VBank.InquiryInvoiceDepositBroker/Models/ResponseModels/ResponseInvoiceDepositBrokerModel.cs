using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.ResponseModels
{
    public class ResponseInvoiceDepositBroker
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("debtorAmount")]
        public decimal? DebtorAmount { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("creditorAmount")]
        public decimal? CreditorAmount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("docNumber")]
        public string DocNumber { get; set; }

        [JsonProperty("chequeNumber")]
        public string ChequeNumber { get; set; }

        [JsonProperty("transactionAmount")]
        public decimal? TransactionAmount { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("transactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("firstNameDestAccountHolder")]
        public string FirstNameDestAccountHolder { get; set; }

        [JsonProperty("lastNameDestAccountHolder")]
        public string LastNameDestAccountHolder { get; set; }

        [JsonProperty("destDepositNumber")]
        public string DestDepositNumber { get; set; }

        [JsonProperty("sourceDepositNumber")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty("transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }
    }
}