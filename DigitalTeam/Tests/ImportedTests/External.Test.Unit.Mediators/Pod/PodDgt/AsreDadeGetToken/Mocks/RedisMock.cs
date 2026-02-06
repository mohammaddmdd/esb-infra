using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.TokenModelBuilder;
namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Mocks
{
    class RedisMock : MockRedisCacheStore
    {
        public async override Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0)
        {
            return JsonConvert.DeserializeObject<T>(ValidTokenModel.ValidModel.ToJson().ToJson());
        }
    }
}