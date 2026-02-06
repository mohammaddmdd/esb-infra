using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseProductShortSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("Price")]
        public decimal? Price { get; set; }
        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValue> AttributeValues { get; set; }
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }
        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }
    }
}
