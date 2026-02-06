using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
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
        public ProductShortBusinessSoftSrv Business { get; set; }
    }

    #region CurrencySrv

    public class CurrencySrv
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    #endregion

    #region AttributeValueSrv

    public class AttributeValueSrv
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    #endregion
}
