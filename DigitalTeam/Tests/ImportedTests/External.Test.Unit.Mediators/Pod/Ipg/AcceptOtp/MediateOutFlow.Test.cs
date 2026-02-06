using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.PodIpg.AcceptOtp.Models;
using Test.Unit.Mediators.Pod.Ipg.AcceptOtp.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.AcceptOtp
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.AcceptOtp.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessCodeModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulResponseWithCode_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.IsSuccessStatusCode = true;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Code);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessTokenModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulResponseWithToken_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.IsSuccessStatusCode = true;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.AccessToken);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.IsSuccessStatusCode = false;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Null(actual.ErrorList);
            Assert.False(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }
    }
}