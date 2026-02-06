using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.Token.Mock
{
    public class MockBackendServiceTokenWithCache : MockBackendCacheService
    {
        public new async Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return JsonConvert.DeserializeObject<T>(BaseResponseModelBuilder.ValidSuccessModel.ToJson().ToJson());
        }
    }

    public class MockBackendServiceTokenWithoutCache : MockBackendCacheService
    {
        public new  async Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return default(T);
        }
    }
}
