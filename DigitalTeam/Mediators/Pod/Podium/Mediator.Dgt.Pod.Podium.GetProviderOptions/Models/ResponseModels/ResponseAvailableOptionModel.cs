using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels
{
    public class ResponseAvailableOption
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("option_ids")]
        public List<long?> OptionIds { get; set; }

        [JsonProperty("deliveries")]
        public List<ResponseDelivery> Deliveries { get; set; }
    }
}
