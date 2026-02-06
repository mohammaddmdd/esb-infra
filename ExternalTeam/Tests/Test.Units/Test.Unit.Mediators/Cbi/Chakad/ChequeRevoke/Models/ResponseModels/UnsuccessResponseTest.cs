using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models.ResponseModels
{
    public class UnsuccessResponseTest:BaseUnsuccessResponseTest
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
}
