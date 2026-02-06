using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.SetInvoiceCheque.Models.ResponseModels
{
    public class ResponseRate
    {
        [JsonProperty("rate")]
        public decimal? Rate { get; set; }

        [JsonProperty("rateCount")]
        public long? RateCount { get; set; }
    }
}