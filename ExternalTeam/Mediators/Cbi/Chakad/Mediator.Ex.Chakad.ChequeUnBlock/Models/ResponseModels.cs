using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models
{
    public class BaseFailedResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class FailedResponse : BaseFailedResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class FailedValidationResponse : BaseFailedResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
