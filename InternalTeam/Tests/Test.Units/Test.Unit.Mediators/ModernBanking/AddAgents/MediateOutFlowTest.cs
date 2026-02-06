using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.AddAgents.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.AddAgents.Shared;
using Xunit;
using System.Net;
using Newtonsoft.Json;
using Test.Unit.Mediators.ModernBanking.AddAgents.Models;

namespace Test.Unit.Mediators.ModernBanking.AddAgents
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.AddAgents.Mediator>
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
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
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
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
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
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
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
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.First(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.NotEmpty(actual.GetJsonPropValue("ErrorList"));

            var failedResponseTestModel = JsonConvert.DeserializeObject<FailedResponseTestModel>(inputTest.RequestBody);
            Assert.Equal(failedResponseTestModel.Errors.First().Key, actual.GetJsonPropValue("ErrorList[0].ParamName"));
            foreach (var error in failedResponseTestModel.Errors)
            {
                for (int i = 0; i < error.Value.Count; i++)
                {
                    Assert.Equal(error.Value[i], actual.GetJsonPropValue($"ErrorList[{i}].Desc"));
                    Assert.Equal(inputTest.RsCode.Last(), actual.GetJsonPropValue($"ErrorList[{i}].Code").ToInt());
                }
            }
        }
    }
}
