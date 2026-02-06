using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.Hoda.GetData.Models;
using Mediator.Ex.Hoda.GetData.Shared;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Hoda.GetData.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Hoda.GetData
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Hoda.GetData.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add(HodaGetDataConst.HodaSpPassword, SystemSettings.RequestManagerOptions.MediatorOptions[HodaGetDataConst.HodaSpPassword]);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.PayLoad);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidFailedResponse_NullResultData(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add(HodaGetDataConst.HodaSpPassword, SystemSettings.RequestManagerOptions.MediatorOptions[HodaGetDataConst.HodaSpPassword]);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Null(actual.ErrorList);
            Assert.False(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponse_NullResultData(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add(HodaGetDataConst.HodaSpPassword, SystemSettings.RequestManagerOptions.MediatorOptions[HodaGetDataConst.HodaSpPassword]);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
        }
    }
}