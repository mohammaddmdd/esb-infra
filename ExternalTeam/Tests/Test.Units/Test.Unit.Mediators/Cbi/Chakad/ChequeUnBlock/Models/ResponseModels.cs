using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models
{
    public class BaseFailedResponseTest
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class FailedResponseTest : BaseFailedResponseTest
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class FailedValidationResponseTest : BaseFailedResponseTest
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
