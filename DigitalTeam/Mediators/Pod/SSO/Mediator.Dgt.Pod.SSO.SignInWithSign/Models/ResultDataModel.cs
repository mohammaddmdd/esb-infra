namespace Mediator.Dgt.Pod.SSO.SignInWithSign.Models
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public string ExpiresIn { get; set; }

        public string Scope { get; set; }

        public string IdToken { get; set; }

        public string DeviceUid { get; set; }

        public string RefreshToken { get; set; }

        public string ActionUrl { get; set; }

        public string Code { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                AccessToken = response.AccessToken,
                ActionUrl = response.ActionUrl,
                DeviceUid = response.DeviceUid,
                ExpiresIn = response.ExpiresIn,
                IdToken = response.IdToken,
                Scope = response.Scope,
                RefreshToken = response.RefreshToken,
                TokenType = response.TokenType,
                Code = response.Code
            };
        }
    }
}
