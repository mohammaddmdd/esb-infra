
using Newtonsoft.Json;

namespace ServiceBus.QueueProvider.Models.CustomModels
{
    public class PodAsyncMessageBasic
    {
        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class PodContentWrapper
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
    }
}
