using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using FluentAssertions;

namespace MediatorTests.Sepah.Standard.Switch.PaymentReportWithCardAuth
{
    public class InputValidation_OnReportByCardTests : MediatorInitializer<Mediator.Switch.PaymentReportWithCardAuth.Mediator>
    {
        #region properties & constructors
        private readonly RequestBuilder _requestBuilder;

        public InputValidation_OnReportByCardTests()
        {
            _requestBuilder = new RequestBuilder();
        }
        #endregion

        [Fact]
        public async Task CardNumber_Should_Be_16_Chars()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithCardNumber("502229102281").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1675);
        }

        [Fact]
        public async Task Pin2_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithPin2("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1038);
        }

        [Fact]
        public async Task CVV2_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithCVV2("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1038);
        }

        [Fact]
        public async Task IClientIP_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithClientIP("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1038);
        }

        [Fact]
        public async Task ExpireMonth_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithExpireMonth("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1111);
        }

        [Fact]
        public async Task ExpireMonth_Should_Has_2_Chars()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithExpireMonth("1").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1111);
        }

        [Fact]
        public async Task ExpireYear_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithExpireYear("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1112);
        }

        [Fact]
        public async Task ExpireYear_Should_Has_2_Chars()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithExpireYear("9").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1112);
        }
    }


}
