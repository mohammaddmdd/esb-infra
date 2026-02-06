using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.TokenEnrollment.Models.SubModels
{
    public class DigitalEnvelope
    {
        [JsonProperty("encryptedKey", NullValueHandling = NullValueHandling.Ignore)]
        public string EncryptedKey { get; set; }

        [JsonProperty("encryptedData")]
        public string EncryptedData { get; set; }

        [JsonProperty("iv")]        
        public string IV { get; set; }
    }
}
