using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResponseModels
{
    public class ResponseBillInfo
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
        
        [JsonProperty("trackId")]
        public string TrackId { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("billId")]
        public string BillId { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("billPaymentCodeId")]
        public long? BillPaymentCodeId { get; set; }
    }
}
