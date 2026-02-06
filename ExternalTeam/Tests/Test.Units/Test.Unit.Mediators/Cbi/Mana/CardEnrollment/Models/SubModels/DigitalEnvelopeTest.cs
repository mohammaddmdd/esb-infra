using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;


namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels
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