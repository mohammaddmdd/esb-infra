using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using UnitTest.Infrastructure;
using Xunit;
using MediatorTests.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace MediatorTests.Public.Core.GetSatnaTransferList
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetSatnaTransferList.Mediator>
    {
        #region properties & constructors
        private readonly RequestModelBuilder _requestModelBuilder;
        private readonly ResponseBuilder _responseBuilder;

        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            _requestModelBuilder = new RequestModelBuilder();
            _responseBuilder = new ResponseBuilder();
        }

        #endregion

        #region Inflow Method Tests

        [Fact]
        public async Task With_Valid_Inputs_Inflow_Method_Should_Build_Core_Xml_Request_Properly()
        {
            var requestModel = _requestModelBuilder.BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.X_Www_Form_Urlencoded_Content.Should().ContainAll(
                $@"key=""firstResult"" value=""{requestModel.FirstResult}",
                $@"key=""maxResult"" value=""{requestModel.MaxResult}",
                $@"key=""requestFromDate"" value=""{requestModel.RequestFromDate}",
                $@"key=""requestToDate"" value=""{requestModel.RequestToDate}",
                $@"key=""costFrom"" value=""{requestModel.CostFrom}",
                $@"key=""costTo"" value=""{requestModel.CostTo}",
                $@"key=""transactionNumber"" value=""{requestModel.TransactionNumber}",
                $@"key=""customerNumber"" value=""{requestModel.CustomerNumber}",
                $@"key=""branchCode"" value=""{requestModel.BranchCode}",
                $@"key=""statusId"" value=""select c.id from ConstantCategoryElement c where c.code='{requestModel.StatusId}'");
        }

        [Fact]
        public async Task If_FirstResult_In_Inputs_Is_Null_Inflow_Method_Should_Set_Core_Xml_Request_With_Zero()
        {
            var requestModel = _requestModelBuilder.WithNullFirstResult().BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.X_Www_Form_Urlencoded_Content.Should().Contain($@"key=""firstResult"" value=""0""");
        }

        [Fact]
        public async Task With_Valid_Inputs_Inflow_Method_Should_Set_ContentType_As_Xml()
        {
            DispatcherMessage.BodyBytes = _requestModelBuilder.BuildValidModelAsJsonAndInBytesFormat();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.ContentType.Should().BeEquivalentTo(ValidTestData.ContentType_XmlFormUrlEncoded);
        }

        [Fact]
        public async Task With_InValid_Inputs_Inflow_Method_Should_Build_Core_Xml_Request_Properly()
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
        public async Task With_Core_Success_Response_Esb_Should_Extract_Response_As_Json_Properly()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCoreSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<EsbResultData>>>(DispatcherMessage.EndPointResponse).ResultData;

            var expected = _responseBuilder.BuildSuccessExpectedEsbResponse();

            actual.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public async Task With_Core_UnSuccess_Response_EsbResponse_Should_Be_Unsuccess()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCoreUnsuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<EsbResultData>>>(DispatcherMessage.EndPointResponse);
            actual.ResultData.Should().BeNull();
            actual.IsSuccess.Should().Be(false);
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

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<EsbResultData>>>(DispatcherMessage.EndPointResponse).ResultData;
            var expected = _responseBuilder.BuildSuccessExpectedEsbResponse();
            actual.Should().BeEquivalentTo(expected);
        }


        #endregion

    }

}
