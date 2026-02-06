using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Sahand.PaymentAppDelete.Shares;

namespace Mediator.Ex.Sahand.PaymentAppDelete.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public Status Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SuccessResponse

    public class SuccessResponse : Response
    {
        [JsonProperty("result")]
        public SuccesResult SuccesResult { get; set; }
    }

    public class SuccesResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReferences")]
        public List<string> TokenUniqueReferences { get; set; }
    }

    #endregion

    #region FailedResponse

    public class FailedResponse : Response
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
