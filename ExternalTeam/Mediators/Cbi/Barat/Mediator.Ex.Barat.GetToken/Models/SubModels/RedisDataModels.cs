using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Barat.GetToken.Models.SubModels
{
    public class RedisData
    {
        public string Token { get; set; }      

        public int? ExpiresInMinute { get; set; }       

        public static RedisData Set(Response  response)
        {
            if (response is null)
                return null;

            return new RedisData
            {
                ExpiresInMinute = response.ExpiresInMinute?.ToSafeInt(),                
                Token = response.Token,                
            };
        }
    }
}
