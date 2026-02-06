using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels
{
    public class DigitalEnvelopeTest
    {
        [JsonProperty("encryptedKey")]
        public string EncryptedKey { get; set; }

        [JsonProperty("encryptedData")]
        public string EncryptedData { get; set; }

        [JsonProperty("iv")]
        public string IV { get; set; }
    }
}
