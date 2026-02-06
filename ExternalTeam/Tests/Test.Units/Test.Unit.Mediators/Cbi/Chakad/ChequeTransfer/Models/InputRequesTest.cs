using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models
{
    public class InputRequestTest
    {
        [JsonProperty("transfer")]
        public TransferTest Transfer { get; set; }
    }
}