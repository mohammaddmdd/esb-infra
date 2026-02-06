using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Pod.Ipg.AccessTokenByCode.Builders.ResponseModelBuilder;
using Mediator.Ex.PodIpg.AccessTokenByCode.Models;


namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByCode
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.AccessTokenByCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;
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
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Count);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.TokenData);            
        }
    }
}
