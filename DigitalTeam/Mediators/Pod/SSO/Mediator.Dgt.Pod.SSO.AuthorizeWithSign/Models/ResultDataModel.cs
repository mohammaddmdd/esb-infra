namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Models
{
    public class ResultData
    {
        public string Code { get; set; }

        public string DeviceUid { get; set; }

        public string AccessToken { get; set; }

        public long? ExpiresIn { get; set; }

        public string IdToken { get; set; }

        public string Scope { get; set; }

        public string TokenType { get; set; }

        public string ActionUrl { get; set; }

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
                TokenType = response.TokenType,
                Code = response.Code
            };
        }

        public static ResultData Create(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            return new ResultData()
            {
                AccessToken = token
            };
        }
    }
}