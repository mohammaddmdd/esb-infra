using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using UnitTest.Infrastructure;
using Xunit;
using MediatorTests.Shared;

namespace MediatorTests.Public.Core.GetPayaTransferList
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetPayaTransferList.Mediator>
    {
        #region properties & constructors
        private readonly RequestModelBuilder _requestModelBuilder;
        private readonly ResponseBuilder _responseBuilder;

        public FlowTest()
        {
            _requestModelBuilder = new RequestModelBuilder();
            _responseBuilder = new ResponseBuilder();
            
        }

        #endregion

        #region Inflow Method Tests

        [Fact]
        public async Task With_Valid_Inputs_Inflow_Method_Should_Build_Core_QueryString_Model_Properly()
        {
            var requestModel = _requestModelBuilder.BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedQueryString = _requestModelBuilder.BuildOutPutDictoryFromRequestmodel(requestModel);

            DispatcherMessage.UrlEncodeParams.Should().Contain(expectedQueryString);
        }


        [Fact]
        public async Task With_Valid_Inputs_Inflow_Method_Should_Set_ContentType_As_PalinText()
        {
            DispatcherMessage.BodyBytes = _requestModelBuilder.BuildValidModelAsJsonAndInBytesFormat();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ContentType.Should().BeEquivalentTo(ValidTestData.ContentType_XmlFormUrlEncoded);
        }

        [Fact]
        public async Task With_InValid_Inputs_Inflow_Method_Should_Build_Core_QueryString_Model_Properly()
        {
            var requestModel = _requestModelBuilder.BuildInvalidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            actual.IsSuccess.Should().Be(false);
        }

        #endregion

        #region OutFlow Method Tests
        [Fact]
        public async Task If_IsSuccessStatusCode_In_DispatcherMessage_Is_False_Then_ExtraValue_Should_Set_With_Empty_Response()
        {
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResponse = DispatcherMessage.GetExtraValue<string>("PayaTransferListResponse");
            var expectedResponse = string.Empty;

            actualResponse.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task With_Core_Success_Response_Esb_Should_Extract_Response_As_Json_Properly()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCoreSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<ResultData>>>(DispatcherMessage.EndPointResponse).ResultData;

            var expected = _responseBuilder.BuildSuccessExpectedEsbResponse();

            actual.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public async Task With_Core_Empty_Success_Response_Esb_Should_FillResultData_With_Empty_Result()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildEmptyCoreSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<ResultData>>>(DispatcherMessage.EndPointResponse).ResultData;

            actual.Should().BeEmpty();
        }

        #endregion

        #region both Flow Method Tests
        [Fact]
        public async Task With_Valid_Data_And_Core_Success_Response_EsbResponse_Should_Be_Success()
        {
            var requestModel = _requestModelBuilder.BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCoreSuccessResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<ResultData>>>(DispatcherMessage.EndPointResponse).ResultData;
            var expected = _responseBuilder.BuildSuccessExpectedEsbResponse();
            actual.Should().BeEquivalentTo(expected);
        }


        #endregion

    }
}
