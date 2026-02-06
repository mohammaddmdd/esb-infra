using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetSingleInstance.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetSingleInstance.Shared;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.ModernBanking.GetSingleInstance
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetSingleInstance.Mediator>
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
            var expectedDesign = inputTest.RequestBody.ToJobject();
            Assert.Equal(expectedDesign.GetJsonPropValue("instance.id"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Id"));
            Assert.Equal(expectedDesign.GetJsonPropValue("instance.workflowDesignId"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("WorkflowDesignId"));
            Assert.Equal(expectedDesign.GetJsonPropValue("instance.starter"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Starter"));
            Assert.Equal(expectedDesign.GetJsonPropValue("instance.currentStateName"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("CurrentStateName"));
            Assert.Equal(expectedDesign.GetJsonPropValue("instance.status"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Status"));
            Assert.Equal(CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expectedDesign.GetJsonPropValue("instance.startTimestamp")))) + " " + DateTime.Parse(expectedDesign.GetJsonPropValue("instance.startTimestamp")).ToString("hh:mm:ss"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("StartTimestamp"));

            if (expectedDesign.GetJsonPropValue("instance.data") != null)
            {
                Assert.Equal(expectedDesign.GetJsonPropValue("instance.data").GetJsonStrPropValue("sourceDeposit"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Data").GetJsonStrPropValue("SourceDeposit"));
                Assert.Equal(expectedDesign.GetJsonPropValue("instance.data").GetJsonStrPropValue("destinationDeposit"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Data").GetJsonStrPropValue("DestinationDeposit"));
                Assert.Equal(expectedDesign.GetJsonPropValue("instance.data").GetJsonStrPropValue("amount"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Data").GetJsonStrPropValue("Amount"));
                Assert.Equal(expectedDesign.GetJsonPropValue("instance.data").GetJsonStrPropValue("sourceComment"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Data").GetJsonStrPropValue("SourceComment"));
                Assert.Equal(expectedDesign.GetJsonPropValue("instance.data").GetJsonStrPropValue("destinationComment"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Data").GetJsonStrPropValue("DestinationComment"));
                Assert.Equal(expectedDesign.GetJsonPropValue("instance.data").GetJsonStrPropValue("paymentId"), actual.GetJsonPropValue($"ResultData").GetJsonStrPropValue("Data").GetJsonStrPropValue("PaymentId"));
            }
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInternalServerError), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_RsCode0(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await CommonExceptionActions(inputTest);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidToken), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidToken_RsCode1865(InputTest inputTest)
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            await CommonExceptionActions(inputTest);
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowBadRequest), MemberType = typeof(ResponseModelBuilderFailed))]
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
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
        #endregion
    }
}