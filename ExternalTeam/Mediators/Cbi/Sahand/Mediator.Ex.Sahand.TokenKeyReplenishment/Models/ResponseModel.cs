using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Sahand.TokenKeyReplenishment.Models.SubModels;

namespace Mediator.Ex.Sahand.TokenKeyReplenishment.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SuccessResponseModel

    public class SahandSuccessResponse : Response
    {
        [JsonProperty("result")]
        public SahandSuccesResultResponse Result { get; set; }
    }

    #endregion

    #region FailedResponseModel

    public class SahandFailedResponse : Response
    {
        [JsonProperty("result")]
        public List<SahandUnsuccesResultResponse> Result { get; set; }
    }

    #endregion
}
