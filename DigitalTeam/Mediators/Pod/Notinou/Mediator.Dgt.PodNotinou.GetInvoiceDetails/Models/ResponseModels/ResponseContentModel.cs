using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetInvoiceDetails.Models.ResponseModels
{
    public class ResponseContent
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("coreId")]
        public long? CoreId { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("paymentType")]
        public string PaymentType { get; set; }

        [JsonProperty("fromDate")]
        public string FromDate { get; set; }

        [JsonProperty("toDate")]
        public string ToDate { get; set; }

        [JsonProperty("timeType")]
        public string TimeType { get; set; }

        [JsonProperty("issueDateTimeStamp")]
        public long? IssueDateTimeStamp { get; set; }

        [JsonProperty("deadlineTimeStamp")]
        public long? DeadlineTimeStamp { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("items")]
        public List<ResponseInvoiceItem> Items { get; set; }

        [JsonProperty("totalPrice")]
        public decimal? TotalPrice { get; set; }

        [JsonProperty("invoiceSettingId")]
        public long? InvoiceSettingId { get; set; }
    }
}