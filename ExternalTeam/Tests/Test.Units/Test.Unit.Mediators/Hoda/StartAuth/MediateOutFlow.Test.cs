using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Hoda.StartAuth.Builders.ResponseModelBuilder;
using Mediator.Ex.Hoda.StartAuth.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Test.Unit.Mediators.Hoda.StartAuth
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Hoda.StartAuth.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("HodaSpPassword", SystemSettings.RequestManagerOptions.MediatorOptions["HodaSpPassword"]);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.RedirectValue);
            Assert.NotNull(actual.ResultData.PayLoad);
            Assert.EndsWith(actual.ResultData.PayLoad.RefID, actual.ResultData.RedirectValue);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidFailedResponse_NullResultData(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("HodaSpPassword", SystemSettings.RequestManagerOptions.MediatorOptions["HodaSpPassword"]);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponse_NullResultData(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("HodaSpPassword", SystemSettings.RequestManagerOptions.MediatorOptions["HodaSpPassword"]);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
        }
    }
}
