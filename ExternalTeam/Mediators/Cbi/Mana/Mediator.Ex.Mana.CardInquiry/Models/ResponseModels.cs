using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Mana.CardInquiry.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SuccessResponseModel

    public class SuccessResponse : Response
    {

        [JsonProperty("result")]
        public SuccesResult SuccesResult { get; set; }
    }

    public class SuccesResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }

    #endregion

    #region FailedResponseModel

    public class FailedResponse : Response
    {
        [JsonProperty("result")]
        public List<Error> FailedResult { get; set; }
    }

    public class Error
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
