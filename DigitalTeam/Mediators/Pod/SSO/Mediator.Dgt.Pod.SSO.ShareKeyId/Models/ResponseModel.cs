using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models
{
    public class Response
    {
        [JsonProperty("keyId")]
        public string KeyId { get; set; }

        [JsonProperty("algorithm")]
        public string Algorithm { get; set; }

        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("expireTime")]
        public long? ExpireTime { get; set; }

        [JsonProperty("keyFormat")]
        public string KeyFormat { get; set; }

        [JsonProperty("userIdentity")]
        public string UserIdentity { get; set; }

        [JsonProperty("secretKey")]
        public string SecretKey { get; set; }

        [JsonProperty("publicKey")]
        public string PublicKey { get; set; }

        [JsonProperty("privateKey")]
        public string PrivateKey { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("shareClients")]
        public List<ResponseShareClient> ShareClients { get; set; }

        [JsonProperty("duplicateClientId")]
        public List<string> DuplicateClientId { get; set; }
    }

}
