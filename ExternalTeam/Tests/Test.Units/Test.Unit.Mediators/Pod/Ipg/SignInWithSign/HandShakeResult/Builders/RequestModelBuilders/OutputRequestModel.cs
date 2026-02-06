
namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.RequestModelBuilders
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
    }
}