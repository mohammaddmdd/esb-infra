using Mediator.Ex.Sahand.TokenChangeStatus.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SuccessResponse : Response
    {
        [JsonProperty("result")]
        public SahandSuccessResponseResult Result { get; set; }
    }

    public class UnSuccessResponse : Response
    {
        [JsonProperty("result")]
        public List<SahandFailedResponseResult> Result { get; set; }
    }   
}
