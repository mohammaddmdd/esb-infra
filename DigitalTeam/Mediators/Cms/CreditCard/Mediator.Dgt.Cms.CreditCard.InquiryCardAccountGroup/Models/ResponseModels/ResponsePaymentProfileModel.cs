using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponsePaymentProfile
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("paymentOrder")]
        public string PaymentOrder { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("autoDebitPaymentProfile")]
        public ResponseAutoDebitPaymentProfile AutoDebitPaymentProfile { get; set; }

        [JsonProperty("limitCreditTransferTransactions")]
        public bool? LimitCreditTransferTransactions { get; set; }

        [JsonProperty("minimumPaymentFormulaStr")]
        public string MinimumPaymentFormulaStr { get; set; }
    }
}
