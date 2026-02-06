using Mediator.Ex.Sahand.CardChangeState.Enums;
using Mediator.Ex.Sahand.CardChangeState.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.CardChangeState.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public Status Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
    public class SuccessResponse : Response
    {
        [JsonProperty("result")]
        public SahandSuccessResponseResult Result { get; set; }
    }      

    public class FailedResponse : Response
    {
        [JsonProperty("result")]
        public List<SahandFailedResponseResult> Result { get; set; }
    }    
}
