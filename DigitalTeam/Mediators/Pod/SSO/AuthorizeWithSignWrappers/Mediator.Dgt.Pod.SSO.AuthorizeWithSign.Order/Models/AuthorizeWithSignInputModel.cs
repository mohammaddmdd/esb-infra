namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models
{
    public class AuthorizeWithSignInput
    {
        public string State { get; set; }

        public string RedirectUri { get; set; }

        public string CallbackUri { get; set; }

        public string ResponseType { get; set; }

        public string Scope { get; set; }

        public string CodeChallenge { get; set; }

        public string CodeChallengeMethod { get; set; }

        public string Referrer { get; set; }

        public string ReferrerType { get; set; }

        public string NationalCode { get; set; }

        public string NationalCodeSerial { get; set; }

        public string Birthdate { get; set; }

        public string LoginAsUserId { get; set; }

        public string LoginAsIdentityType { get; set; }

        public string LoginAsIdentity { get; set; }

        public string LoginAsRelativeNationalCode { get; set; }

        public string LoginAsUsernameChild { get; set; }

        public static AuthorizeWithSignInput Create(string responseType)
        {
            if (string.IsNullOrWhiteSpace(responseType))
                return null;

            return new AuthorizeWithSignInput()
            {
                ResponseType = responseType
            };
        }
    }
}