using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models.ResponseModels
{
    public class UnsuccessValidationResponseTest : BaseUnsuccessResponseTest
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}