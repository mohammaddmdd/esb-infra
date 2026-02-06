using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Sahand.CardUpdate
{
    public class SahandResponse
    {
        [JsonProperty("status")]
        public Status Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SuccessResponseModel

    public class SahandSuccessResponse : SahandResponse
    {

        [JsonProperty("result")]
        public SahandSuccesResult SuccesResult { get; set; }
    }

    public class SahandSuccesResult
    {
        [JsonProperty("trace")]
        public int Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public List<string> TokenUniqueReference { get; set; }
    }

    #endregion

    #region FailedResponseModel

    public class SahandFailedResponse : SahandResponse
    {
        [JsonProperty("result")]
        public List<SahandError> FailedResult { get; set; }
    }

    public class SahandError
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

    #endregion
}
