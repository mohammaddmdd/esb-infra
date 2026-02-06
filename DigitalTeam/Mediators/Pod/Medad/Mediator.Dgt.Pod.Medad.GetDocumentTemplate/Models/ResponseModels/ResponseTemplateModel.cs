using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResponseModels
{
    public class ResponseTemplate
    {
        [JsonProperty("list")]
        public List<ResponseTemplateInfo> List { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("offset")]
        public long? Offset { get; set; }

        [JsonProperty("size")]
        public long? Size { get; set; }
    }
}