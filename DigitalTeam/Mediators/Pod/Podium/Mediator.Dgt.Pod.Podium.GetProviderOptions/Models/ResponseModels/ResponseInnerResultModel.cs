using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("options")]
        public List<ResponseOption> Options { get; set; }

        [JsonProperty("available_options")]
        public List<ResponseAvailableOption> AvailableOptions { get; set; }
    }
}
