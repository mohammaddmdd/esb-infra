using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.ModernBanking.DownloadHashFiles.Models
{
    public class ResponseModel
    {
        [JsonProperty("documents")]
        public List<Document> Documents { get; set; }
    }

    public class Document
    {
        [JsonProperty("hashFile")]
        public string HashFile { get; set; }
    }

    public class ErrorResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}