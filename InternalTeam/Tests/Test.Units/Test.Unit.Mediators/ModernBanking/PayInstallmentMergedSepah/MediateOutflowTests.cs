using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Shared;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.PayInstallmentMergedSepah.Mediator>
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
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            var expected = inputTest.RequestBody.ToJobject();
            Assert.Equal(expected.GetJsonPropValue("TransactionDate"), actual.GetJsonPropValue("ResultData.TransactionDate"));
            Assert.Equal(expected.GetJsonPropValue("DocumentNumber"), actual.GetJsonPropValue("ResultData.DocumentNumber"));
            Assert.Equal(expected.GetJsonPropValue("TransactionCode"), actual.GetJsonPropValue("ResultData.TransactionCode"));
        }
        [Fact]
        public async Task MediateOutFlow_InternalServerError_RsCode3217()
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
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }
        [Fact]
        public async Task MediateOutFlow_Unauthorized_RsCode1865()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowUnauthorizedResponse;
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
        public async Task MediateOutFlow_NoContent_RsCode0()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.NoContent;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal((int)RsCodeType.UnknownError, actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }
        [Fact]
        public async Task MediateOutFlow_BadRequest_RsCode1038()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowValidationErrorResponse;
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
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.NotEmpty(actual.GetJsonPropValue("ErrorList"));
        }
    }
}