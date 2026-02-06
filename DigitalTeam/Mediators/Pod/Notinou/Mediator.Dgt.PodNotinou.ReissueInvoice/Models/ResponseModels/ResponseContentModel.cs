using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.ReissueInvoice.Models.ResponseModels
{
    public class ResponseContent
    {
        [JsonProperty("fromDate")]
        public string FromDate { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("issueDateTimeStamp")]
        public long? IssueDateTimeStamp { get; set; }

        [JsonProperty("paymentType")]
        public string PaymentType { get; set; }

        [JsonProperty("timeType")]
        public string TimeType { get; set; }

        [JsonProperty("toDate")]
        public string ToDate { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("coreId")]
        public long? CoreId { get; set; }

        [JsonProperty("deadlineTimeStamp")]
        public long? DeadlineTimeStamp { get; set; }

        [JsonProperty("invoiceSettingId")]
        public long? InvoiceSettingId { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }
    }
}
