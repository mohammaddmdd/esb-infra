using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResponseModels
{
    internal class ResponseProductPrice
    {
        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("discount")]
        public decimal? Discount { get; set; }

        [JsonProperty("eventIds")]
        public List<long?> EventIds { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("productId")]
        public long? ProductId { get; set; }

        [JsonProperty("productName")]
        public string ProductName { get; set; }

        [JsonProperty("sum")]
        public decimal? Sum { get; set; }
    }
}