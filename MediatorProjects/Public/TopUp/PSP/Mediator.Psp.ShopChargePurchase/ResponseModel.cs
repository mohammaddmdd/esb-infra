using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Psp.ShopChargePurchase
{
    public class SuccessResponseModel
    {
        [JsonProperty(PropertyName = "invoiceId")]
        public string InvoiceId { get; set; }
        [JsonProperty(PropertyName = "responseCode")]
        public string ResponseCode { get; set; }
        [JsonProperty(PropertyName = "responseMessage")]
        public string ResponseMessage { get; set; }
        [JsonProperty(PropertyName = "transactionId")]
        public string TransactionId { get; set; }
        [JsonProperty(PropertyName = "otherParams")]
        public string OtherParams { get; set; }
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
