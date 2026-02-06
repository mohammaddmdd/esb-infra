using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Builders.TokenModelBuilder;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Mocks
{
    class RedisMock : MockRedisCacheStore
    {
        public async override Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return JsonConvert.DeserializeObject<T>(ValidTokenModel.ValidModel.ToJson().ToJson());
        }
    }
}