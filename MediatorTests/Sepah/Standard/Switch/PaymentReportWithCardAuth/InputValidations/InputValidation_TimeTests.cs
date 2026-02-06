using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using FluentAssertions;

namespace MediatorTests.Sepah.Standard.Switch.PaymentReportWithCardAuth
{
    public class InputValidation_TimeTests : MediatorInitializer<Mediator.Switch.PaymentReportWithCardAuth.Mediator>
    {
        #region properties & constructors
        private readonly RequestBuilder _requestBuilder;

        public InputValidation_TimeTests()
        {
            _requestBuilder = new RequestBuilder();
        }
        #endregion

        [Fact]
        public async Task TimeFrom_Is_Optionald()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTimeFrom("").BuildRequestAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        }

        [Theory]
        [InlineData("1250")]
        [InlineData("12:50")]
        public async Task TimeFrom_Should_Be_In_HHmmss_Format(string timeFrom)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTimeFrom(timeFrom).BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1652);
        }

        [Fact]
        public async Task TimeTo_Is_Optionald()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTimeTo("").BuildRequestAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        }

        [Theory]
        [InlineData("1250")]
        [InlineData("12:50")]
        public async Task TimeTo__Should_Be_In_HHmmss_Format(string timeTo)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTimeTo(timeTo).BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1652);
        }

    }


}
