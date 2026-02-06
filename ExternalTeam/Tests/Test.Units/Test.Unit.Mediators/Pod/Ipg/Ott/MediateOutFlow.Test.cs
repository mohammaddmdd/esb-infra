using Xunit;
using System;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.Ott.Models;
using Mediator.Ex.PodIpg.Ott.Shared;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Pod.Ipg.Ott.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Pod.Ipg.Ott
{

    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.Ott.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.Null(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);

        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions[OttConsts.ExpireTime] = SystemSettings.RequestManagerOptions.MediatorOptions[OttConsts.ExpireTime];
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);
        }
        [Fact]
        public async Task MediateInFlow_GenerateUnsuccessStatusCode_ThrowsException()
        {
            try
            {
                DispatcherMessage.IsSuccessStatusCode = false;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.OperationFailedProblem.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                
            }
        }
    }
}
