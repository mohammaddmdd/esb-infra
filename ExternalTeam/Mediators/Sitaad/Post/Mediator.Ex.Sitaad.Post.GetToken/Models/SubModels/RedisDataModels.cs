
namespace Mediator.Ex.Sitaad.Post.GetToken.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public static RedisData Create(Data resultData)
        {
            if(resultData is null) 
                return null;

            return new RedisData
            {
                AccessToken = resultData.AccessToken,
                TokenType = resultData.TokenType,
                ExpiresIn = resultData.ExpiresIn
            };
        }
    }
}
