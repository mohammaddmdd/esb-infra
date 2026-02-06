using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.StartInstance.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.StartInstance.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.StartInstance
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.StartInstance.Mediator>
    {

        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {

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
            var expected = inputTest.RequestBody.ToJobject();
            Assert.Equal(expected.GetJsonPropValue("instanceId"), actual.GetJsonPropValue($"ResultData.InstanceId"));
            
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInternalServerError), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InternalServerErrorInvalidData_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await CommonExceptionActions(inputTest);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidToken), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidToken_RsCode1865(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            await CommonExceptionActions(inputTest);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequestWithBusinessValidationError), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidValueFormat_RsCode1650(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequest), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_BadRequest_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        #region Private methods
        private async Task CommonExceptionActions(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
            {
                requestBody = inputTest.RequestBody;
            }
            else
            {
                requestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            
        }
        #endregion
    }
}
