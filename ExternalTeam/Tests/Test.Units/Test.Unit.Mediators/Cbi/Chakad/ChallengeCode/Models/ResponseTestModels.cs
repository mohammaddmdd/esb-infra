using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models
{
    public class ResponseTest
    {
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }

        [JsonProperty("activationTicketId")]
        public string ActivationTicketId { get; set; }
    }

    public class BaseUnsuccessResponseTest
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class UnsuccessResponseTest : BaseUnsuccessResponseTest
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class UnsuccessValidationResponseTest : BaseUnsuccessResponseTest
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
