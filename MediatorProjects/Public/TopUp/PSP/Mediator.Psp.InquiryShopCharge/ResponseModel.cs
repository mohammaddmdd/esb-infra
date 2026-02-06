using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Psp.InquiryShopCharge
{
    public class SuccessResponseModel
    {
        [JsonProperty(PropertyName = "resultCode")]
        public string ResultCode { get; set; }
        [JsonProperty(PropertyName = "resultMsg")]
        public string ResultMsg { get; set; }
        [JsonProperty(PropertyName = "invoiceId")]
        public string InvoiceId { get; set; }
        [JsonProperty(PropertyName = "operatorResponseCode")]
        public string OperatorResponseCode { get; set; }
        [JsonProperty(PropertyName = "operatorResponseMsg")]
        public string OperatorResponseMsg { get; set; }
    }
    public class FailedResponseModel
    {
        [JsonProperty(PropertyName = "timestamp")]
        public string Timestamp { get; set; }
        [JsonProperty(PropertyName = "status")]
        public string Status { get; set; }
        [JsonProperty(PropertyName = "error")]
        public string Error { get; set; }
        [JsonProperty(PropertyName = "message")]
        public string Message { get; set; }
        [JsonProperty(PropertyName = "path")]
        public string Path { get; set; }
    }
}
