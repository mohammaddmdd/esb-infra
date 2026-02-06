using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using FluentAssertions;

namespace MediatorTests.Sepah.Standard.Switch.PaymentReportWithCardAuth
{
    public class InputValidation_DateTests : MediatorInitializer<Mediator.Switch.PaymentReportWithCardAuth.Mediator>
    {
        #region properties & constructors
        private readonly RequestBuilder _requestBuilder;

        public InputValidation_DateTests()
        {
            _requestBuilder = new RequestBuilder();
        }
        #endregion

        [Fact]
        public async Task DateFrom_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithDateFrom("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1130);
        }

        [Theory]
        [InlineData("1399/01/01")]
        [InlineData("1399-01-01")]
        [InlineData("notNumericString")]
        public async Task DateFrom_Should_Be_In_Format(string dateFrom)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithDateFrom(dateFrom).BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1130);
        }

        [Fact]
        public async Task DateFrom_Should_Be_In_Valid_Shamsi_Range()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithDateFrom("20200812").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1130);
        }

        [Fact]
        public async Task DateTo_Is_Optional()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithDateTo("").BuildRequestAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        }

        [Theory]
        [InlineData("1399/01/01")]
        [InlineData("1399-01-01")]
        [InlineData("notNumericString")]
        public async Task DateTo_Should_Be_In_Format(string dateTo)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithDateTo(dateTo).BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1131);
        }

        [Fact]
        public async Task DateTo_Should_Be_In_Valid_Shamsi_Range()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithDateTo("20200812").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1131);
        }
    }


}
