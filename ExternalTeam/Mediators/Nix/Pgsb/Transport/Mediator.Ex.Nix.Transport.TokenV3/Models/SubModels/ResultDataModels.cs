namespace Mediator.Ex.Nix.Transport.TokenV3.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public long? ExpiresIn { get; set; }

        public string TokenType { get; set; }

        public string Scope { get; set; }

        public string RefreshToken { get; set; }

        public static ResultData Create(Data response)
        { 
            if(response is null)
                return null;

            return new ResultData
            { 
                AccessToken = response.AccessToken,
                ExpiresIn = response.ExpiresIn,
                TokenType = response.TokenType,
                Scope = response.Scope,
                RefreshToken = response.RefreshToken                
            };
        }

        public static ResultData Create(RedisData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                AccessToken = response.AccessToken,
                ExpiresIn = response.ExpiresIn,
                TokenType = response.TokenType,
                Scope = response.Scope,
                RefreshToken = response.RefreshToken
            };
        }
    }
}
