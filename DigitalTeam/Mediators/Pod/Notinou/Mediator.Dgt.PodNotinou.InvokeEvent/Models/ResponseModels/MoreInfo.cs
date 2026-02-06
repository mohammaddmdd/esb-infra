using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.ResponseModels
{
    public class MoreInfo
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
    }
}