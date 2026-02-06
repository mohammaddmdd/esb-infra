using System;

namespace Mediator.Ex.Topup.Ebtekar.Token.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public string RefreshToken { get; set; }

        public DateTime Issued { get; set; }

        public DateTime Expires { get; set; }


        public static ResultData Set(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                AccessToken = response.Access_token,
                Expires = response.Expires,
                Issued = response.Issued,
                RefreshToken = response.Refresh_token,
                TokenType = response.Token_type
            };
        }

        public static ResultData Set(CacheRedis response)
        {
            if (response == null) return null;

            return new ResultData
            {
                AccessToken = response.Access_token,
                Expires = response.Expires,
                Issued = response.Issued,
                RefreshToken = response.Refresh_token,
                TokenType = response.Token_type
            };
        }
    }
}
