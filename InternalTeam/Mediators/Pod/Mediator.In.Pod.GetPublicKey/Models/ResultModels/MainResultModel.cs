using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pod.GetPublicKey.Models.ResponseModels
{
    public class MainResult
    {
        [JsonProperty("keyId")]
        public string KeyId { get; set; }

        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("algorithm")]
        public string Algorithm { get; set; }

        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("publicKey")]
        public string PublicKey { get; set; }

        [JsonProperty("userIdentity")]
        public string UserIdentity { get; set; }

        [JsonProperty("expireTime")]
        public long? ExpireTime { get; set; }

        [JsonProperty("keyFormat")]
        public string KeyFormat { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}
