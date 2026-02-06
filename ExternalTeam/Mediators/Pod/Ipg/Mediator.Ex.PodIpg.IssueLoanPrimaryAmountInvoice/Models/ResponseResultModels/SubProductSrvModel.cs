using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseSubProductSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("previewInfo")]
        public ResponseImageInfoSrv PreviewInfo { get; set; }

        [JsonProperty("availableCount")]
        public decimal? AvailableCount { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("discount")]
        public decimal? Discount { get; set; }

        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValueSrv> AttributeValues { get; set; }
    }
}
