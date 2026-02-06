using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseSubProducts
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("previewInfo")]
        public ResponsePreviewInfo PreviewInfo { get; set; }
        [JsonProperty("availableCount")]
        public decimal? AvailableCount { get; set; }
        [JsonProperty("price")]
        public decimal? Price { get; set; }
        [JsonProperty("discount")]
        public decimal? Discount { get; set; }
        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValue> AttributeValues { get; set; }
    }
}
