using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("size")]
        public int? Size { get; set; }

        [JsonProperty("offset")]
        public int? Offset { get; set; }

        [JsonProperty("blockList")]
        public List<ResponseBlock> BlockList { get; set; }
    }
}