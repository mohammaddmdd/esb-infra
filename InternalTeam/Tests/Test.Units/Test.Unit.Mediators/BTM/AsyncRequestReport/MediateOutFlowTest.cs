using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BTM.AsyncRequestReport.Builders.RequestModelBuilder;
using Test.Unit.Mediators.BTM.AsyncRequestReport.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.BTM.AsyncRequestReport
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.BTM.AsyncRequestReport.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.OutFlowSuccessResponse), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_ReturnBodyBytes(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;
            DispatcherMessage.MediatorNamespaces.Clear();
            DispatcherMessage.MediatorNamespace = "Mediator.In.BTM.AsyncRequestReport";

            var validModel = BaseRequestModelBuilder.ValidModel;
            DispatcherMessage.BodyBytes = BaseRequestModelBuilder.ValidModel.ToJson().ConvertToBytes();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.GetExtraValue<string>($"RESPONSE-{DispatcherMessage.MediatorNamespace.ToUpper()}"));
            Assert.Equal(DispatcherMessage.GetExtraValue<string>($"RESPONSE-{DispatcherMessage.MediatorNamespace.ToUpper()}"), inputTest.RequestBody);
            Assert.NotEmpty(DispatcherMessage.BodyBytes);

            var outputRequest = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(validModel.FromDate, outputRequest.GetJsonStrPropValue("FromTransactionDate"));
            Assert.Equal(validModel.ToDate, outputRequest.GetJsonStrPropValue("ToTransactionDate"));
            Assert.Equal(validModel.TransactionId, outputRequest.GetJsonStrPropValue("TransactionId"));
            Assert.Equal(validModel.AsyncTrackerId, outputRequest.GetJsonStrPropValue("AsyncTrackerId"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.OutFlowFailedResponse), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_ReturnSuccessResult(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToSafeBool());
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToSafeInt());
            Assert.Equal("InProgress", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal("BatchPaya", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionKind"));
            Assert.False(DispatcherMessage.FlowState);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponse_ReturnRsCode1108()
        {
            var inputTest = ResponseModelBuilder.OutFlowAsyncTrackerIdNotFoundResponse;
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToSafeBool());
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToSafeInt());
            Assert.False(DispatcherMessage.FlowState);
        }
    }
}
