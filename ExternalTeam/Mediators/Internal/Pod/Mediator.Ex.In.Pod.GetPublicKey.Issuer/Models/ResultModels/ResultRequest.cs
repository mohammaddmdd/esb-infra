namespace Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models.ResultModels
{
    public class ResultRequest
    {
        public string KeyId { get; set; }

        public string PublicKey { get; set; }

        public string UserIdentity { get; set; }
        public static ResultRequest Create(EsbResult esbResult)
        {
            if (esbResult == null)
            {
                return null;
            }
           return new ResultRequest
            {
                KeyId = esbResult.KeyId,
                PublicKey = esbResult.PublicKey,
                UserIdentity = esbResult.UserIdentity
            };

        }
    }
}