using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResponseModels
{
    internal class ResponseContent
    {
        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("fromDate")]
        public string FromDate { get; set; }

        [JsonProperty("toDate")]
        public string ToDate { get; set; }

        [JsonProperty("timeType")]
        public string TimeType { get; set; }

        [JsonProperty("productPrices")]
        public List<ResponseProductPrice> ProductPrices { get; set; }
    }
}