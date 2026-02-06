using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using FluentAssertions.Json;
using Mediator.Cms.GetCardGroups;
using MediatorTests.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using UnitTest.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Cms.GetCardGroups
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetCardGroups.Mediator>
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

        [Fact]
        public async Task With_Valid_Inputs_Inflow_Method_Should_Build_CMS_QueryString_Request_Properly()
        {
            var requestModel = _requestModelBuilder.BuildValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointModel.QueryStrings.Should().Contain(_requestModelBuilder.GetRequestModelAsDictionary());
        }

        [Fact]
        public async Task With_InValid_Inputs_Inflow_Method_Should_Throw_MediatorException()
        {
            var requestModel = _requestModelBuilder.BuildInValidModel();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel.ToJson());

            Func<Task> act = async () =>  await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            act.Should().Throw<MediatorException>();
        }

        [Fact]
        public async Task With_Core_Success_Response_Esb_Should_Extract_Response_As_Json_Properly()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCmsSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JToken.Parse(DispatcherMessage.EndPointResponse);

            var expected = JToken.Parse(_responseBuilder.BuildSuccessExpectedEsbResponse());

            actual.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public async Task With_Core_UnSuccess_Response_Esb_Should_Extract_UnSuccess_Response_As_Json_Properly()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildCmsUnSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JToken.Parse(DispatcherMessage.EndPointResponse);

            var expected = JToken.Parse(_responseBuilder.BuildUnSuccessExpectedEsbResponse());

            actual.Should().BeEquivalentTo(expected);
        }
    }
}
