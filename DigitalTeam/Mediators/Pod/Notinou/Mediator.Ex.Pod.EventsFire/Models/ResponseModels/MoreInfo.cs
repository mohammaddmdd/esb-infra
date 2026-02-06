using Newtonsoft.Json;

namespace Mediator.Ex.Pod.EventsFire.Models.ResponseModels
{
    public class MoreInfo
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
    }
}