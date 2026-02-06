using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Sahand.RequestActivationCode.Models.SubModels;

namespace Mediator.Ex.Sahand.RequestActivationCode.Models
{
    public class SahandResponse
    {
        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SuccessResponseModel

    public class SahandSuccessResponse : SahandResponse
    {
        [JsonProperty("result")]
        public SahandSuccesResponseResult Result { get; set; }
    }

    #endregion

    #region FailedResponseModel

    public class SahandFailedResponse : SahandResponse
    {
        [JsonProperty("result")]
        public List<SahandUnsuccesResponseResult> Result { get; set; }
    }

    #endregion
}
