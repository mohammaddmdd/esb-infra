using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetInstanceHistory.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using System;
using Test.Unit.Mediators.ModernBanking.GetInstanceHistory.Shared;

namespace Test.Unit.Mediators.ModernBanking.GetInstanceHistory
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetInstanceHistory.Mediator>
    {

        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {

            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidDataWithCancelationDetail_Success()
        {
            var inputTest = _responseModelBuilderSuccess.OutFlowValidDataWithCancelationDetail;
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
            var expectedDesign = inputTest.RequestBody.ToJobject();
            Assert.Equal(expectedDesign.GetJsonPropValue("cancelationDetail.actorUserId"), actual.GetJsonPropValue($"ResultData.CancelationDetail.ActorUserId"));
            Assert.Equal(CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expectedDesign.GetJsonPropValue("cancelationDetail.timestamp")))) + " " + DateTime.Parse(expectedDesign.GetJsonPropValue("cancelationDetail.timestamp")).ToString("hh:mm:ss"), actual.GetJsonPropValue($"ResultData.CancelationDetail.Timestamp"));

            for (int i = 0; i < expectedDesign.GetJsonPropValue("transitions").ToJArray().Count; i++)
            {
                var expected = inputTest.RequestBody.ToJobject().GetJsonPropValue("transitions").ToJArray()[i].ToJson().ToJobject();
                Assert.Equal(expected.GetJsonPropValue("transitionId"), actual.GetJsonPropValue($"ResultData.Result[{i}].TransitionId"));
                Assert.Equal(CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expected.GetJsonPropValue("timestamp")))) + " " + DateTime.Parse(expected.GetJsonPropValue("timestamp")).ToString("hh:mm:ss"), actual.GetJsonPropValue($"ResultData.Result[{i}].Timestamp"));
                Assert.Equal(expected.GetJsonPropValue("actorUserId"), actual.GetJsonPropValue($"ResultData.Result[{i}].ActorUserId"));
                Assert.Equal(expected.GetJsonPropValue("data.isSigned"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.IsSigned"));
            }
        }
        [Fact]
        public async Task MediateOutFlow_ValidDataWithoutCancelationDetail_Success()
        {
            var inputTest = _responseModelBuilderSuccess.OutFlowValidDataWithoutCancelationDetail;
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
            var expectedDesign = inputTest.RequestBody.ToJobject();
            Assert.Empty(actual.GetJsonPropValue($"ResultData.CancelationDetail.ActorUserId"));
            Assert.Empty(actual.GetJsonPropValue($"ResultData.CancelationDetail.Timestamp"));

            for (int i = 0; i < expectedDesign.GetJsonPropValue("transitions").ToJArray().Count; i++)
            {
                var expected = inputTest.RequestBody.ToJobject().GetJsonPropValue("transitions").ToJArray()[i].ToJson().ToJobject();
                Assert.Equal(expected.GetJsonPropValue("transitionId"), actual.GetJsonPropValue($"ResultData.Result[{i}].TransitionId"));
                Assert.Equal(CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expected.GetJsonPropValue("timestamp")))) + " " + DateTime.Parse(expected.GetJsonPropValue("timestamp")).ToString("hh:mm:ss"), actual.GetJsonPropValue($"ResultData.Result[{i}].Timestamp"));
                Assert.Equal(expected.GetJsonPropValue("actorUserId"), actual.GetJsonPropValue($"ResultData.Result[{i}].ActorUserId"));
                Assert.Equal(expected.GetJsonPropValue("data.isSigned"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.IsSigned"));
            }
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInternalServerError), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_RsCode0(InputTest inputTest)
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
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequestWithoutErrorValidation), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidDataWithValidationError_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequestWithErrorValidation), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidDataWithoutValidationError_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequest), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidValueFormat_RsCode1650(InputTest inputTest)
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
