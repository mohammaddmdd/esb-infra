using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.CreateContract.Models
{
    internal class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public List<string> Message { get; set; }
    }
}
