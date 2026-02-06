using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Barat.GetToken.Models.SubModels
{
    public class ResultData
    {
        public string Token { get; set; }        

        public int? ExpiresInMinute { get; set; }       

        public static ResultData SetFromResponse(Response  response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Token = response.Token,
                ExpiresInMinute = response.ExpiresInMinute?.ToSafeInt()               
            };
        }

        public static ResultData SetFromRedis(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {
                Token = redisData.Token,
                ExpiresInMinute = redisData.ExpiresInMinute
            };
        }
    }
}
