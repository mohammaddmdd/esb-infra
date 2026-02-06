namespace Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models
{
    public class EsbResult
    {
        public string KeyId { get; set; }

        public string ExpireTime { get; set; }

        public string Identifier { get; set; }

        public string Algorithm { get; set; }

        public string ClientId { get; set; }

        public string PublicKey { get; set; }

        public string UserIdentity { get; set; }

        public string KeyFormat { get; set; }

        public string Error { get; set; }

        public string ErrorDescription { get; set; }

        public UserModel User { get; set; }

    }
}
