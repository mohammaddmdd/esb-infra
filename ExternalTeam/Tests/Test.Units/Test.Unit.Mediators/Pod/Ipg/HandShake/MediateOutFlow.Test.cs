using Mediator.Ex.PodIpg.HandShake.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;


namespace Test.Unit.Mediators.Pod.Ipg.HandShake
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.HandShake.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;
            SetApiOptionEx();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetApiOptionEx();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.Algorithm);
            Assert.NotNull(actual.ResultData.Client);
            Assert.NotNull(actual.ResultData.Device);
            Assert.NotNull(actual.ResultData.ExpiresIn);
            Assert.NotEmpty(actual.ResultData.KeyId);
            Assert.NotEmpty(actual.ResultData.PublicKey);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.NullModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_NullResponse(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetApiOptionEx();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.KeyId);
        }

        private void SetApiOptionEx()
        {
            DispatcherMessage.ApiOptions["Dgt-PodIpgHandShake-CacheLimitSize"] = "10";
            DispatcherMessage.StaticValues.Add("Dgt-PodIpgHandShake-HasRedis", "true");
        }
    }
}
