using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseSupportDepositProfile
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("purchasePriority")]
        public long? PurchasePriority { get; set; }

        [JsonProperty("balancePriority")]
        public long? BalancePriority { get; set; }

        [JsonProperty("extraPaymentPriority")]
        public long? ExtraPaymentPriority { get; set; }

        [JsonProperty("transferSupported")]
        public bool? TransferSupported { get; set; }

        [JsonProperty("transferToSupported")]
        public bool? TransferToSupported { get; set; }

        [JsonProperty("depositSupported")]
        public bool? DepositSupported { get; set; }

        [JsonProperty("resolveVarianceSupported")]
        public bool? ResolveVarianceSupported { get; set; }

        [JsonProperty("refundPurchaseSupported")]
        public bool? RefundPurchaseSupported { get; set; }
    }
}
