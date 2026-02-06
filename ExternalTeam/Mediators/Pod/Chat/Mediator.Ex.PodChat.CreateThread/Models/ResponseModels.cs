using Newtonsoft.Json;

namespace Mediator.Ex.PodChat.CreateThread.Models
{   
    public class Response
    {
        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class PodContentWrapper
    {
        [JsonProperty("subjectId")]
        public ulong? SubjectId { get; set; }
    }
}
