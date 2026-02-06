using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Sahand.CardTokensInquiry.Models.SubModels;

namespace Mediator.Ex.Sahand.CardTokensInquiry.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SuccessResponse : Response
    {
        [JsonProperty("result")]
        public SuccessResponseResult Result { get; set; }
    }

    public class UnSuccessResponse : Response
    {
        [JsonProperty("result")]
        public List<FailedResponseResult> Result { get; set; }
    }
}
