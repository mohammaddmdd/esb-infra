namespace Mediator.Ex.PodIpg.AcceptOtp.Models.ResultModels
{
    public class AccessTokenResult
    {
        public string AccessToken { get; set; }

        public string DeviceUid { get; set; }

        public long? ExpiresIn { get; set; }

        public string IdToken { get; set; }

        public string Scope { get; set; }

        public string TokenType { get; set; }

        internal static AccessTokenResult Set(Response response)
        {
            if (string.IsNullOrEmpty(response.AccessToken) && !string.IsNullOrEmpty(response.Code))
                return null;

            return new AccessTokenResult
            {
                AccessToken = response.AccessToken,
                DeviceUid = response.DeviceUid,
                ExpiresIn = response.ExpiresIn,
                IdToken = response.IdToken,
                Scope = response.Scope,
                TokenType = response.TokenType
            };
        }
    }
}
