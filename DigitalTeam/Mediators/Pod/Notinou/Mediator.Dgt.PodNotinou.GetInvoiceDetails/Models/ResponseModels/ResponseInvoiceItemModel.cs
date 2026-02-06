using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceDetails.Models.ResponseModels
{
    public class ResponseInvoiceItem
    {
        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("discount")]
        public decimal? Discount { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
