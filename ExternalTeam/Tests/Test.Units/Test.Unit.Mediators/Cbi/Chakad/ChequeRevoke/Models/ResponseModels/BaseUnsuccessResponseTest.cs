
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models.ResponseModels
{
    public class BaseUnsuccessResponseTest
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
}
