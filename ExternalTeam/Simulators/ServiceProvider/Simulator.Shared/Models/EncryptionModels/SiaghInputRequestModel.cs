using Newtonsoft.Json;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class SiaghInputRequest
    {
        public string SiaghData { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }

    }
    public class SiaghData
    {
        [JsonProperty("LetterNumber")]
        public string LetterNumber { get; set; }

        [JsonProperty("Organization")]
        public long? Organization { get; set; }

        [JsonProperty("AccountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("PersonType")]
        public long? PersonType { get; set; }

        [JsonProperty("PersonCode")]
        public string PersonCode { get; set; }

        [JsonProperty("IsReal")]
        public bool IsReal { get; set; }

        [JsonProperty("BlockAmount")]
        public decimal? BlockAmount { get; set; }

        [JsonProperty("DueDate")]
        public string DueDate { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Confirmation")]
        public string Confirmation { get; set; }
    }
}
