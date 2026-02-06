namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result.Models.AuthorizeWithSignResults
{
    public class AuthorizeWithSignResultData
    {
        public string Code { get; set; }

        public string DeviceUid { get; set; }

        public string AccessToken { get; set; }

        public string ExpiresIn { get; set; }

        public string IdToken { get; set; }

        public string Scope { get; set; }

        public string TokenType { get; set; }

        public string ActionUrl { get; set; }
    }
}