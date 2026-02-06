
namespace Mediator.Ex.IranianRanking.AccountLogin.Models.SubModels
{
    public class CacheRedis
    {        
        public string AccessToken { get; set; }
        
        public string RefreshToken { get; set; }

        public static CacheRedis Set(Response response)
        {
            if(response == null) return null;

            return new CacheRedis
            {
                AccessToken = response.Data?.AccessToken,
                RefreshToken = response.Data?.RefreshToken,
            };
        }
    }
}
