using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.ResponseModels
{
    public class Content
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("moreInfo")]
        public MoreInfo MoreInfo { get; set; }
    }
}