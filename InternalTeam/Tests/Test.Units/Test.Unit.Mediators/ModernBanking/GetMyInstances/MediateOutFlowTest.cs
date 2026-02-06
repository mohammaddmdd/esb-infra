using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetMyInstances.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetMyInstances
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetMyInstances.Mediator>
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
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            var expectedDesign = inputTest.RequestBody.ToJobject();
            Assert.Equal(expectedDesign.GetJsonPropValue("instances.pageSize"), actual.GetJsonPropValue($"ResultData.PageSize"));
            Assert.Equal(expectedDesign.GetJsonPropValue("instances.pageNumber"), actual.GetJsonPropValue($"ResultData.PageNumber"));
            Assert.Equal(expectedDesign.GetJsonPropValue("instances.total"), actual.GetJsonPropValue($"ResultData.Total"));

            for (int i = 0; i < expectedDesign.GetJsonPropValue("instances.results").ToJArray().Count; i++)
            {
                var expected = inputTest.RequestBody.ToJobject().GetJsonPropValue("instances.results").ToJArray()[i].ToJson().ToJobject();
                Assert.Equal(expected.GetJsonPropValue("id"), actual.GetJsonPropValue($"ResultData.Result[{i}].Id"));
                Assert.Equal(expected.GetJsonPropValue("workflowDesignId"), actual.GetJsonPropValue($"ResultData.Result[{i}].WorkflowDesignId"));
                Assert.Equal(expected.GetJsonPropValue("starter"), actual.GetJsonPropValue($"ResultData.Result[{i}].Starter"));
                Assert.Equal(expected.GetJsonPropValue("currentStateName"), actual.GetJsonPropValue($"ResultData.Result[{i}].CurrentStateName"));
                Assert.Equal(expected.GetJsonPropValue("status"), actual.GetJsonPropValue($"ResultData.Result[{i}].Status"));
                Assert.Equal(expected.GetJsonPropValue("data.sourceDeposit"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.SourceDeposit"));
                Assert.Equal(expected.GetJsonPropValue("data.destinationDeposit"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.DestinationDeposit"));
                Assert.Equal(expected.GetJsonPropValue("data.amount"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.Amount"));
                Assert.Equal(expected.GetJsonPropValue("data.sourceComment"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.SourceComment"));
                Assert.Equal(expected.GetJsonPropValue("data.destinationComment"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.DestinationComment"));
                Assert.Equal(expected.GetJsonPropValue("data.paymentId"), actual.GetJsonPropValue($"ResultData.Result[{i}].Data.PaymentId"));
                Assert.Equal(CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expected.GetJsonPropValue("startTimestamp")))) + " " + DateTime.Parse(expected.GetJsonPropValue("startTimestamp")).ToString("hh:mm:ss"), actual.GetJsonPropValue($"ResultData.Result[{i}].StartTimestamp"));
                Assert.Equal(expected.GetJsonPropValue("rowVersion"), actual.GetJsonPropValue($"ResultData.Result[{i}].RowVersion"));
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
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequest), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidValueFormat_RsCode1650(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequestWithoutErrorValidation), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidValueFormat_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await CommonExceptionActions(inputTest);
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
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
        }
        #endregion
    }
}
