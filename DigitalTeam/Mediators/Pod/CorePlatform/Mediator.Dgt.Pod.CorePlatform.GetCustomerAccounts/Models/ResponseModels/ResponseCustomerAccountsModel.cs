using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetCustomerAccounts.Models.ResponseModels
{
    public class ResponseCustomerAccounts
    {
        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("accountTypeCode")]
        public string AccountTypeCode { get; set; }

        [JsonProperty("accountTypeName")]
        public string AccountTypeName { get; set; }

        [JsonProperty("depositable")]
        public bool? Depositable { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("depositIban")]
        public string DepositIban { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

        [JsonProperty("registeredInSayyahDate")]
        public long? RegisteredInSayyahDate { get; set; }

        [JsonProperty("customerRelationWithDepositPersian")]
        public string CustomerRelationWithDepositPersian { get; set; }

        [JsonProperty("customerRelationWithDepositEnglish")]
        public string CustomerRelationWithDepositEnglish { get; set; }

        [JsonProperty("portion")]
        public string Portion { get; set; }

        [JsonProperty("individualOrSharedDeposit")]
        public string IndividualOrSharedDeposit { get; set; }

        [JsonProperty("longTerm")]
        public bool? LongTerm { get; set; }

        [JsonProperty("special")]
        public bool? Special { get; set; }

        [JsonProperty("accountState")]
        public string AccountState { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("expireDate")]
        public long? ExpireDate { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("withdrawableAmount")]
        public decimal? WithdrawableAmount { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

    }
}
