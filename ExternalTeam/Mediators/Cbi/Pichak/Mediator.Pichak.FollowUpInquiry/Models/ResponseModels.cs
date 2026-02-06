using Newtonsoft.Json;

namespace Mediator.Pichak.FollowUpInquiry.Models
{
    

    #region SuccessResponse
    public class SuccessResponse 
    {
        [JsonProperty("duration")]
        public string Duration { get; set; }

        [JsonProperty("resultType")]
        public int? ResultType { get; set; }

        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }

        [JsonProperty("requestTime")]
        public string RequestTime { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }
    }

    #endregion

    #region FailedResponse

   
    public class FailedResponseBase 
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
    public class FailedResponse : FailedResponseBase
    {

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
    public class FailedValidationResponse : FailedResponseBase
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
    #endregion

}
