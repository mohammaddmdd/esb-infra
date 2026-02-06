using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models
{
    public class RealSignerTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }
    }
}