using FluentAssertions;
using Mediator.Charging.TopUpChargeReverse;
using MediatorTests.Sepah.Standard.BillCharge.Charge.SharedHelpers;
using ServiceBus.ApiGateway.BTM.Helpers;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using MediatorTests.Shared;
using MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse.Builders;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse
{
    public class OutFlowTests : MediatorInitializer<Mediator.Charging.TopUpChargeReverse.Mediator>
    {
        #region properties & constructors
        private const string BillChargeUsername = "BillChargeUsername";
        private ResponseBuilder _responseBuilder;
        public OutFlowTests()
        {
            _responseBuilder = new ResponseBuilder();
            PrerequisiteProvider.PrepareDispatcher(RequestManager, DispatcherMessage);
            PrerequisiteProvider.AddOption(RequestManager, BillChargeUsername, BillChargeUsername).Wait();

            DispatcherMessage.BodyBytes = new RequestBuilder().BuildAsBytes();
            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).Wait();
        }
        #endregion
        
        [Fact]
        public async Task With_Success_Bcp_Response_ResponseModel_Should_Be_Success()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildSuccessBcpResponse();
            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expected = _responseBuilder.BuildSuccessResponseModel();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardSuccessResponse<ResponseModel>>();

            actual.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public async Task With_UnSuccess_Bcp_Response_ResponseModel_Should_Be_As_UnSuccess()
        {
            DispatcherMessage.EndPointResponse = _responseBuilder.BuildUnSuccessBcpResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expected = _responseBuilder.BuildUnSuccessResponseModel();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
            actual.Should().BeEquivalentTo(expected);
        }

    }
}
