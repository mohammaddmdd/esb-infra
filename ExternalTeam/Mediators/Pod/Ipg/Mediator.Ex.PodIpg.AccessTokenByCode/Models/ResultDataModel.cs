
namespace Mediator.Ex.PodIpg.AccessTokenByCode.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public int Count { get; set; }

        public TokenData TokenData { get; set; }

        public static ResultData Set(Response response, ResponseTokenData tokenData)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                TokenData = TokenData.Set(tokenData)
            };
        }
    }

    public class TokenData
    {
        public string AccessToken { get; set; }

        public string DeviceUid { get; set; }

        public long? ExpiresIn { get; set; }

        public string IdToken { get; set; }

        public string RefreshToken { get; set; }

        public string Scope { get; set; }

        public string TokenType { get; set; }

        public static TokenData Set(ResponseTokenData tokenData)
        {
            if (tokenData == null || !string.IsNullOrWhiteSpace(tokenData.Error))
                return null;

            return new TokenData()
            {
                AccessToken = tokenData.AccessToken,
                DeviceUid = tokenData.DeviceUid,
                ExpiresIn = tokenData.ExpiresIn,
                IdToken = tokenData.IdToken,
                RefreshToken = tokenData.RefreshToken,
                Scope = tokenData.Scope,
                TokenType = tokenData.TokenType
            };
        }
    }
}
