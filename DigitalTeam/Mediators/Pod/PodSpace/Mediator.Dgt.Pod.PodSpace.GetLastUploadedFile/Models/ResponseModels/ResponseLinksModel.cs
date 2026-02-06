using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels
{
    public class ResponseLinks
    {
        [JsonProperty("nextPage")]
        public string NextPage { get; set; }
    }
}
