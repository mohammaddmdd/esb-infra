using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Shared;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.TransactionCeilingInfo.Mediator>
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

            for (int i = 0; i < inputTest.RequestBody.ToJArray().Count; i++)
            {
                var expected = inputTest.RequestBody.ToJArray()[i].ToJson().ToJobject();
                Assert.Equal(expected.GetJsonPropValue("action"), actual.GetJsonPropValue($"ResultData.Result[{i}].Action"));
                Assert.Equal(expected.GetJsonPropValue("sourceTransfer.type"), actual.GetJsonPropValue($"ResultData.Result[{i}].SourceTransfer.Type"));
                Assert.Equal(expected.GetJsonPropValue("sourceTransfer.value"), actual.GetJsonPropValue($"ResultData.Result[{i}].SourceTransfer.Value"));
                Assert.Equal(expected.GetJsonPropValue("destTransfer.type"), actual.GetJsonPropValue($"ResultData.Result[{i}].DestTransfer.Type"));
                Assert.Equal(expected.GetJsonPropValue("destTransfer.value"), actual.GetJsonPropValue($"ResultData.Result[{i}].DestTransfer.Value"));
                Assert.Equal(expected.GetJsonPropValue("currency"), actual.GetJsonPropValue($"ResultData.Result[{i}].Currency"));
                Assert.Equal(expected.GetJsonPropValue("periodType"), actual.GetJsonPropValue($"ResultData.Result[{i}].PeriodType"));
                Assert.Equal(expected.GetJsonPropValue("allowableAmount"), actual.GetJsonPropValue($"ResultData.Result[{i}].AllowableAmount"));
                Assert.Equal(expected.GetJsonPropValue("sumAmount"), actual.GetJsonPropValue($"ResultData.Result[{i}].SumAmount"));
                Assert.Equal(expected.GetJsonPropValue("remainAmount"), actual.GetJsonPropValue($"ResultData.Result[{i}].RemainAmount"));
            }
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
        public async Task MediateOutFlow_RecordNotFound_RsCode1122()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowRecordNotFound;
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
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidValueFormat_RsCode1650()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowInvalidValueFormat;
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
            var innerRsCode = actual.GetJsonPropValue("ErrorList[0].Code").ToSafeInt();
            Assert.Equal((int)RsCodeType.WrongInputParameters, innerRsCode);
        }
    }
}
