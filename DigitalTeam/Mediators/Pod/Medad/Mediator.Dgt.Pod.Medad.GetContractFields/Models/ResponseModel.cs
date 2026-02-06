using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetContractFields.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public List<string> Message { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("result")]
        public object Result { get; set; }
    }
}
