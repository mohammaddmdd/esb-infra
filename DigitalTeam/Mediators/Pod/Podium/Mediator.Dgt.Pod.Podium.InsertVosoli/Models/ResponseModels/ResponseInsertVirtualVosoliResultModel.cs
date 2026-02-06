using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InsertVosoli.Models.ResponseModels
{
    public class ResponseInsertVirtualVosoliResult
    {
        [JsonProperty("string")]
        public List<string> String { get; set; }
    }
}