using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseProductShortSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValueSrv> AttributeValues { get; set; }

        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrencySrv Currency { get; set; }

        [JsonProperty("business")]
        public ResponseBusinessSoftSrv Business { get; set; }
    }
}
