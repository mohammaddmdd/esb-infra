using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models.SubModels
{
    public class SahandSuccessResponseResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }
    }

    public class SahandFailedResponseResult
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
