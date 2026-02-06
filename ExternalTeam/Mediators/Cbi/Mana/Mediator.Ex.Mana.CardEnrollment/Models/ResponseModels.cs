using Mediator.Ex.Mana.CardEnrollment.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Mana.CardEnrollment.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SeccessResponse

    public class SuccessResponse : Response
    {        
        [JsonProperty("result")]
        public SuccessResponseResult Result { get; set; }
    }

    #endregion

    #region FailedResponse

    public class FailedResponse : Response
    {
        [JsonProperty("result")]
        public List<FailedResponseResult> Result { get; set; }
    }

    #endregion

}
