using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChequeRevoke.Models
{
    public class BaseUnsuccessResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class UnsuccessResponse : BaseUnsuccessResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class UnsuccessValidationResponse : BaseUnsuccessResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
