using FluentAssertions;
using Mediator.Charging.TopUpChargeReverse;
using MediatorTests.Sepah.Standard.BillCharge.Charge.SharedHelpers;
using ServiceBus.ApiGateway.BTM.Helpers;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse.Builders;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse
{
    public class InFlowTests : MediatorInitializer<Mediator.Charging.TopUpChargeReverse.Mediator>
    {
        #region properties & constructors
        private const string BillChargeUsername = "BillChargeUsername";
        private RequestBuilder _requestBuilder;
        public InFlowTests()
        {
            _requestBuilder = new RequestBuilder();
            PrerequisiteProvider.PrepareDispatcher(RequestManager, DispatcherMessage);
            PrerequisiteProvider.AddOption(RequestManager, BillChargeUsername, BillChargeUsername).Wait();
        }

        #endregion

        [Fact]
        public async Task BillChargeUsername_Shaould_Be_Added_To_The_Beginning_Of_The_Guid_In_BcpRequestModel()
        {

            DispatcherMessage.BodyBytes = _requestBuilder.BuildAsBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var bcpModel = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<BcpRequestModel>();
            bcpModel.Guid.Should().StartWith(BillChargeUsername);
        }

        [Fact]
        public async Task BcpModel_Sender_Field_Should_Set_With_CiefSenderName_Value()
        {
            var ciefSenderName = "CifSender";
            PrerequisiteProvider.AddOption(RequestManager, "CifSender", ciefSenderName).Wait();
            DispatcherMessage.BodyBytes = _requestBuilder.BuildAsBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var bcpModel = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<BcpRequestModel>();
            bcpModel.Sender.Should().Be(ciefSenderName);
        }

        [Fact]
        public async Task BcpModel_Should_Fill_with_RequestModel_Properly()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.BuildAsBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedBcpModel = _requestBuilder.BuildBcpModelUponRequestModel();
            var actualBcpModel = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<BcpRequestModel>();

            actualBcpModel.Should().BeEquivalentTo(expectedBcpModel, options => options.Excluding(obj => obj.Guid).Excluding(obj => obj.Sender));
        }

        [Fact]
        public async Task DispatcherMessage_HttpMethod_Should_Be_Post_After_Calling_InFlow_Method_With_Valid_Data()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.BuildAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.HttpMethod.Should().BeEquivalentTo(HttpMethodType.Post);
        }

        [Fact]
        public async Task DispatcherMessage_ContentType_Should_Be_Json_After_Calling_InFlow_Method_With_Valid_Data()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.BuildAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ContentType.Should().BeEquivalentTo("application/json");
        }
        //get token is integration??
        //todo: logger tests
    }
}
