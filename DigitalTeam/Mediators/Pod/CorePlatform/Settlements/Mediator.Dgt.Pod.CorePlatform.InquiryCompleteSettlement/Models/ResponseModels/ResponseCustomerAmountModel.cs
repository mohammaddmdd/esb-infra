using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseCustomerAmount
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("currencySrv")]
        public ResponseCustomerAmountCurrency CurrencySrv { get; set; }

        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonProperty("walletName")]
        public string WalletName { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("block")]
        public bool? Block { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("isAutoSettle")]
        public bool? IsAutoSettle { get; set; }

        [JsonProperty("hasWillBeBlock")]
        public bool? HasWillBeBlock { get; set; }

        [JsonProperty("hasWithdrawBlock")]
        public bool? HasWithdrawBlock { get; set; }

        [JsonProperty("hasDepositBlock")]
        public bool? HasDepositBlock { get; set; }

        [JsonProperty("debtAmount")]
        public decimal? DebtAmount { get; set; }

        [JsonProperty("pan")]
        public string Pan { get; set; }

        [JsonProperty("cardActive")]
        public bool? CardActive { get; set; }

        [JsonProperty("grantorSupplyAccountSrv")]
        public ResponseGrantorSupplyAccount GrantorSupplyAccountSrv { get; set; }

        [JsonProperty("cartable")]
        public bool? Cartable { get; set; }
    }
}