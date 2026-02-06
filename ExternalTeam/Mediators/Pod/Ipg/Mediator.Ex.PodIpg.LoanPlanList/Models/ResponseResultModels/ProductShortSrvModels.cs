using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels
{
    public class ProductShortSrv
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
        public List<AttributeValueSrv> AttributeValues { get; set; }

        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }

        [JsonProperty("currency")]
        public CurrencySrv Currency { get; set; }

        [JsonProperty("business")]
        public BusinessSoftSrv Business { get; set; }
    }   
}
