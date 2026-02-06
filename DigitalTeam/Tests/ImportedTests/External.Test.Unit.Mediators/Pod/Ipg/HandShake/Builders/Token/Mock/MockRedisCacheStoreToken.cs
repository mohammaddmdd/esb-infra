using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.Token.Mock
{
    public class MockRedisCacheStoreToken : MockRedisCacheStore
    {
        public async override Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return JsonConvert.DeserializeObject<T>(RedisTokenModelBuilder.ValidModel.Response.ToJson().ToJson());
        }
    }
    public class MockRedisCacheStoreTokenUnSucsses : MockRedisCacheStore
    {
        public async override Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return null;
        }
    }
}
