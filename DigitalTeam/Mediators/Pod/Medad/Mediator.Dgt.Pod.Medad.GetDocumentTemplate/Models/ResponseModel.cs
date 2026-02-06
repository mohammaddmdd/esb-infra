using Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseTemplate Result { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public List<string> Message { get; set; }
    }
}