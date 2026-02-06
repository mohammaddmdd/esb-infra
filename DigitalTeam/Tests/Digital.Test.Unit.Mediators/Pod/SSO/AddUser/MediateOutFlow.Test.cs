using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.AddUser.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Shared.Models;
using Mediator.Ex.Pod.AddUser.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.AddUser
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Pod.AddUser.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            var responseHeader = new Dictionary<string, string[]>
                {
                    { "Location",new string[]{ "http://accounts.pod.ir/users/22159708" } }
                };
            DispatcherMessage.ResponseHeaders = responseHeader;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            var responseHeader = new Dictionary<string, string[]>
                {
                    { "Location",new string[]{ "http://accounts.pod.ir/users/22159708" } }
                };
            DispatcherMessage.ResponseHeaders = responseHeader;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.IdToken);
            Assert.True(actual.IsSuccess);
        }
    }
}