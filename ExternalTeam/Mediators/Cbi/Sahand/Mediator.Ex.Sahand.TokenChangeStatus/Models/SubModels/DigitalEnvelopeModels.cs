using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models.SubModels
{
    public class DigitalEnvelope
    {
        [JsonProperty("encryptedKey")]
        public string EncryptedKey { get; set; }

        [JsonProperty("encryptedData")]
        public string EncryptedData { get; set; }

        [JsonProperty("iv")]
        public string IV { get; set; }
    }
}
