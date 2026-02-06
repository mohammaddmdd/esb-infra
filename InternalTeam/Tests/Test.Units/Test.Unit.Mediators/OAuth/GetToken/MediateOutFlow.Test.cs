using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.OAuth.GetToken.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.OAuth.GetToken
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.OAuth.GetToken.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        private readonly ResponseModelBuilderFailed _responseModelBuilderUnSuccess;

        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            _responseModelBuilderUnSuccess = new ResponseModelBuilderFailed();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            SuccessCommonAssertion();
        }
        [Fact]
        public async Task MediateOutFlow_ValidDataAndUseCashMemory_Success()
        {
            DispatcherMessage.StaticValues["Esb-Sso-UseCacheToken"] = "true";
            DispatcherMessage.ApiOptions["Esb-SSO-GapTime"] = RandomGenerator.StringMaker.GetNumeric(2);
            await SuccessCommonAssertion();
        }
        [Fact]
        public async Task MediateOutFlow_InvalidDataWithBadRequest_UnSuccess()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            UnsuccessCommonAssertion();
        }
        [Fact]
        public async Task MediateOutFlow_InvalidDataWithInternalServerError_UnSuccess()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            UnsuccessCommonAssertion();
        }
        #region Private Methods
        private async Task SuccessCommonAssertion()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("access_token"), actual.GetJsonPropValue("ResultData.AccessToken"));
            Assert.Equal(expected.GetJsonPropValue("token_type"), actual.GetJsonPropValue("ResultData.TokenType"));
            Assert.Equal(expected.GetJsonPropValue("expires_in"), actual.GetJsonPropValue("ResultData.ExpiresIn"));
            Assert.Equal(expected.GetJsonPropValue("scope"), actual.GetJsonPropValue("ResultData.Scope"));
            Assert.Equal(expected.GetJsonPropValue("iat"), actual.GetJsonPropValue("ResultData.Iat"));
        }
        private async Task UnsuccessCommonAssertion()
        {
            var inputTest = _responseModelBuilderUnSuccess.OutFlowInvalidData;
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
            var expected = inputTest.RequestBody.ToJobject();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("error"), actual.GetJsonPropValue("ResultData.Error"));
            Assert.Equal(expected.GetJsonPropValue("error_description"), actual.GetJsonPropValue("ResultData.ErrorDescription"));

        }
        #endregion
    }
}