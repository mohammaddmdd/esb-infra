using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.SignNamadByUserId.Models
{
    public class Response
    {
        [JsonProperty("keyId")]
        public string KeyId { get; set; }

        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("signature")]
        public string Signature { get; set; }

        [JsonProperty("signAlgorithm")]
        public string SignAlgorithm { get; set; }

        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}