using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels
{
    public class ResponseGetLastFile
    {
        [JsonProperty("entity")]
        public ResponseFolder Entity { get; set; }

        [JsonProperty("list")]
        public List<ResponseFolderInformation> List { get; set; }

        [JsonProperty("breadcrumb")]
        public List<ResponseBreadcrumb> Breadcrumb { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("links")]
        public ResponseLinks Links { get; set; }

    }
}
