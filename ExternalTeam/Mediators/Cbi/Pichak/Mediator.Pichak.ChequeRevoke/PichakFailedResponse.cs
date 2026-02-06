using Newtonsoft.Json;
using System.Collections.Generic;


namespace Mediator.Pichak.ChequeRevoke
{
    public class FailedResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class PichackFailedResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class PichackFailedValidationResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }

    }
}
