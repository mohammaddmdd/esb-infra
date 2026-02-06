
namespace Mediator.Ex.PodIpg.HandShake.Result.Models
{
    internal class OutputRequest
    {
        public string State { get; set; }

        public string ClientId { get; set; }

        public string RedirectUri { get; set; }

        public string CallbackUri { get; set; }

        public string ResponseType { get; set; }

        public string Scope { get; set; }

        public string Identity { get; set; }

        public string IdentityType { get; set; }

        public string CodeChallenge { get; set; }

        public string CodeChallengeMethod { get; set; }

        public string Referrer { get; set; }

        public string ReferrerType { get; set; }

        public string KeyId { get; set; }

        public string LinkDeliveryType { get; set; }

        public string DisContinueUrl { get; set; }

        public string ResetPasswordUrl { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string keyId)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                CallbackUri = inputRequest.CallbackUri,
                ClientId = inputRequest.ClientId,
                CodeChallenge = inputRequest.CodeChallenge,
                CodeChallengeMethod = inputRequest.CodeChallengeMethod,
                DisContinueUrl = inputRequest.DisContinueUrl,
                Identity = inputRequest.Identity,
                KeyId = keyId,
                IdentityType = inputRequest.IdentityType,
                LinkDeliveryType = inputRequest.LinkDeliveryType,
                RedirectUri = inputRequest.RedirectUri,
                Referrer = inputRequest.Referrer,
                ReferrerType = inputRequest.ReferrerType,
                ResetPasswordUrl = inputRequest.ResetPasswordUrl,
                Scope = inputRequest.Scope,
                ResponseType = inputRequest.ResponseType,
                State = inputRequest.State
            };
        }
    }
}