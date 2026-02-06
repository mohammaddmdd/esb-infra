using Newtonsoft.Json;
using System.Collections.Generic;


namespace Mediator.Pichak.DynamicInfoInquiry
{
    public class FailedResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class PichakFailedResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }        
    }

    public class PichakFailedValidationResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }       
    }
}
