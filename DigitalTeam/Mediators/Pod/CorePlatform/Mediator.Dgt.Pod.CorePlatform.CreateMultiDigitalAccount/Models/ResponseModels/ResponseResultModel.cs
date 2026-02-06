using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("depositIban")]
        public string DepositIban { get; set; }

        [JsonProperty("accountTypeName")]
        public string AccountTypeName { get; set; }

        [JsonProperty("accountTypeCode")]
        public string AccountTypeCode { get; set; }

        [JsonProperty("accountState")]
        public string AccountState { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("expireDate")]
        public long? ExpireDate { get; set; }

        [JsonProperty("customerRelationWithDepositPersian")]
        public string CustomerRelationWithDepositPersian { get; set; }

        [JsonProperty("customerRelationWithDepositEnglish")]
        public string CustomerRelationWithDepositEnglish { get; set; }

        [JsonProperty("individualOrSharedDeposit")]
        public string IndividualOrSharedDeposit { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("depositable")]
        public bool? Depositable { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty("portion")]
        public string Portion { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

        [JsonProperty("creator")]
        public ResponseUser Creator { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("transferToUser")]
        public ResponseTransferToUser TransferToUser { get; set; }

        [JsonProperty("longTerm")]
        public bool? LongTerm { get; set; }

        [JsonProperty("special")]
        public bool? Special { get; set; }
    }
}