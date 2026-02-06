using FluentAssertions;
using MediatorTests.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetSamCodeWithBranch
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetSamCodeWithBranch.Mediator>
    {
        private readonly RequestModelBuilder _requestModelBuilder;
        private readonly ResponseBuilder _responseBuilder;

        public FlowTest()
        {
            _requestModelBuilder = new RequestModelBuilder();
            _responseBuilder = new ResponseBuilder();
        }


        #region Inflow Method Tests

        [Fact]
        public async Task With_Valid_Inputs_Inflow_Method_Should_Build_Valid_Core_Xml_Request()
        {
            var requestModel = _requestModelBuilder.BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.X_Www_Form_Urlencoded_Content.Should().ContainAll(
                $@"key=""branchCode"" value=""{requestModel.BranchCode}""");
        }

        [Fact]
        public void If_BranchCode_Is_Null_Inflow_Method_Should_Throw_MediatorException()
        {
            var requestModel = _requestModelBuilder.BuildNullOrEmptyParameterModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            Func<Task> inflow = async () => await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            inflow.Should().Throw<MediatorException>();
        }

        #endregion

        [Fact]
        public async Task With_Invalid_Data_And_Core_Unsuccess_Response_EsbResponse_Should_Be_Unsuccess()
        {
            var requestModel = _requestModelBuilder.BuildInvalidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCoreUnsuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

            actual.IsSuccess.Should().Be(false);
        }

        [Fact]
        public async Task With_Valid_Data_And_Core_Success_Response_EsbResponse_Should_Be_Success()
        {
            var requestModel = _requestModelBuilder.BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCoreSuccessResponse(requestModel.BranchCode);

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<EsbResultData>>(DispatcherMessage.EndPointResponse).ResultData;
            var expected = _responseBuilder.BuildSuccessExpectedEsbResponse(requestModel.BranchCode);
            actual.Should().BeEquivalentTo(expected);
        }
    }
}
