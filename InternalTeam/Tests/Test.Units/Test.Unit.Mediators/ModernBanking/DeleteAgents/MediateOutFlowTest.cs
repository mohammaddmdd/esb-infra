using Newtonsoft.Json;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.DeleteAgents.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.DeleteAgents.Shared;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.DeleteAgents
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.DeleteAgents.Mediator>
    {
        private readonly ResponseModelBuilderFailed _responseModelBuilderFailed;
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {
            _responseModelBuilderFailed = new ResponseModelBuilderFailed();
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = testResponse;
            
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_RsCode0()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowInvalidData;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = testResponse;
            
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidToken_RsCode1865()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowInvalidToken;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_BadRequest_RsCode1650()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowBadRequest;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = testResponse;

            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.First(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
        }
    }
}  