using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels
{
    public class ResponseList
    {
        [JsonProperty("formType")]
        public string FormType { get; set; }

        [JsonProperty("fileHash")]
        public string FileHash { get; set; }

        [JsonProperty("attachments")]
        public List<string> Attachments { get; set; }

        [JsonProperty("uploader")]
        public ResponseUploader Uploader { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("created")]
        public long? Created { get; set; }

        [JsonProperty("updated")]
        public long? Updated { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("branchId")]
        public long? BranchId { get; set; }

        [JsonProperty("trackId")]
        public string TrackId { get; set; }

        [JsonProperty("details")]
        public ResponseDetails Details { get; set; }

        [JsonProperty("papers")]
        public List<ResponsePapers> Papers { get; set; }
    }
}