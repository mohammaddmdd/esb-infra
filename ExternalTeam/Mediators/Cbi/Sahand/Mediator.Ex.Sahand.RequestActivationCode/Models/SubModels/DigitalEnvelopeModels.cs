using System;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.RequestActivationCode.Models.SubModels
{
    [Serializable]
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
