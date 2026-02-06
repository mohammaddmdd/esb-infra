using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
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


    public class DigitalEnvelopeResult
    {                
        public string EncryptedData { get; set; }
        
        public string IV { get; set; }

        public static DigitalEnvelopeResult Create(DigitalEnvelope digitalEnvelope)
        {
            if(digitalEnvelope is null)
                return null;

            return new DigitalEnvelopeResult
            {
                EncryptedData = digitalEnvelope.EncryptedData,
                IV = digitalEnvelope.IV,
            };
        }
    }
}
