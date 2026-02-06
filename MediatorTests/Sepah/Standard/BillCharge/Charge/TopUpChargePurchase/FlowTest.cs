using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using MediatorTests.Sepah.Standard.BillCharge.Charge.SharedHelpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.TopUpChargePurchase
{
    public class FlowTest : MediatorInitializer<Mediator.Charging.TopUpChargePurchase.Mediator>
    {
        public FlowTest()
        {
            PrerequisiteProvider.PrepareDispatcher(RequestManager ,DispatcherMessage);
        }

        #region Inflow Tests
        [Fact]
        public async Task Mediator_With_ValidData_After_Calling_InFlow_Method_DispatcherMessage_HttpMethod_Should_Be_Post()
        {
            DispatcherMessage.BodyBytes = new RequestBuilder().Build();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.HttpMethod.Should().BeEquivalentTo(HttpMethodType.Post);
        }

        [Fact]
        public async Task Mediator_With_ValidData_DispatcherMessage_ContentType_Should_Be_Json()
        {
            DispatcherMessage.BodyBytes = new RequestBuilder().Build();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.ContentType.Should().BeEquivalentTo("application/json");
        }

        [Fact]
        public async Task Mediator_With_ValidData_DispatcherMessage_SecondaryBodyBytes_Should_Filled_With_Valid_Data()
        {
            DispatcherMessage.BodyBytes = new RequestBuilder().Build();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.SecondaryBodyBytes.Should().NotContainNulls();
        }

        #region Input Rules
        public static IEnumerable<object[]> InvalidProductIds => new List<object[]> { new object[] { "00" }, new object[] { "01" }, new object[] { "05" }, };
        public static IEnumerable<object[]> InvalidTopupTypes => new List<object[]> { new object[] { 3 }, new object[] { 4 }, new object[] { 0 }, };

        [Fact]
        public void Mediator_With_InValidData_It_Should_Throws_MediatorException()
        {
            DispatcherMessage.BodyBytes = new RequestBuilder().BuildInvalidInstance();

            Mediator.Invoking(async y => await y.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService))
                .Should()
                .Throw<MediatorException>();
        }


        [Theory]
        [MemberData(nameof(InvalidTopupTypes))]
        public void With_InValid_TopupTypes_It_Should_Throws_MediatorException(int topupType)
        {
            DispatcherMessage.BodyBytes = new RequestBuilder().WithTopupType(topupType).Build();

            Mediator.Invoking(async y => await y.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService))
                .Should()
                .Throw<MediatorException>();
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task With_Valid_TopupType_It_Should_Call_Inflow_Without_Exception(int topupType)
        {
            DispatcherMessage.BodyBytes = new RequestBuilder().WithTopupType(topupType).Build();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        }

        #endregion

        #endregion
    }
}
