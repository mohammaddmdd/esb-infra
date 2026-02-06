using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Sahand.PaymentAppEnrollment.Models.SubModels
{
    [Serializable]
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
