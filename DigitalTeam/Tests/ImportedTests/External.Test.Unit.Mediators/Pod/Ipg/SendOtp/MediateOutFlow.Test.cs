using Xunit;
using System.Net;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.PodIpg.SendOtp.Models.Results;
using Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Pod.Ipg.SendOtp
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.SendOtp.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.OK;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidFailedResponse_NullResultData(InputTest inputTest)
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
