using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Psp.ShopPinInquiry
{
    public class ResponseModel
    {
        [JsonProperty(PropertyName = "resultMsg")]
        public string ResultMsg { get; set; }

        [JsonProperty(PropertyName = "resultCode")]
        public string ResultCode { get; set; }

        [JsonProperty(PropertyName = "requestTime")]
        public string RequestTime { get; set; }

        [JsonProperty(PropertyName = "responseTime")]
        public string ResponseTime { get; set; }

        [JsonProperty(PropertyName = "invoiceId")]
        public string InvoiceId { get; set; }

        [JsonProperty(PropertyName = "data")]
        public List<ResponseData> DataList { get; set; }
    }

    public class ResponseData
    {
        [JsonProperty(PropertyName = "purchasedTime")]
        public string PurchasedTime { get; set; }

        [JsonProperty(PropertyName = "expirationDate")]
        public string ExpirationDate { get; set; }

        [JsonProperty(PropertyName = "code")]
        public string Code { get; set; }

        [JsonProperty(PropertyName = "serialNumber")]
        public string SerialNumber { get; set; }

    }
}
