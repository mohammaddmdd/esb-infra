using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Pod.SSO.ShareKeyId.Result.Models.SubModels
{
    public class ShareKeyIdResultData
    {
        public string KeyId { get; set; }
        public string Algorithm { get; set; }
        public string Identifier { get; set; }
        public string ClientId { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public string SecretKey { get; set; }
        public string UserIdentity { get; set; }
        public string KeyFormat { get; set; }
        public string ExpireTime { get; set; }
        public ShareKeyIdResultUser User { get; set; }
        public List<ShareKeyIdResultShareClient> ShareClients { get; set; }
        public List<string> DuplicateClientId { get; set; }

    }
}
