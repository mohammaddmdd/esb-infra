using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models
{
    public class ChequeSignerTest
    {
        [JsonProperty("signer")]
        public RealSignerTest Signer { get; set; }
        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }
    }
}