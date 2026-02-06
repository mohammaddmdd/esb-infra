using Test.Unit.Infrastructure;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Mediators.Cbi.Simata.Token.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.Token.Mocks
{
    public class MockBackendServiceToken: MockBackendCacheService
    {
        public new async  Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return JsonConvert.DeserializeObject<T>(RedisTokenModelBuilder.ValidModel.ToJson().ToJson());
        }
    }
}
