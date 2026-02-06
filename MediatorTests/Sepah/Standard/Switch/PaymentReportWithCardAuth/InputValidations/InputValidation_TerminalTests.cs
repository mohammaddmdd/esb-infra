using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using FluentAssertions;

namespace MediatorTests.Sepah.Standard.Switch.PaymentReportWithCardAuth
{
    public class InputValidation_TerminalTests : MediatorInitializer<Mediator.Switch.PaymentReportWithCardAuth.Mediator>
    {
        #region properties & constructors
        private readonly RequestBuilder _requestBuilder;

        public InputValidation_TerminalTests()
        {
            _requestBuilder = new RequestBuilder();
        }
        #endregion

        [Fact]
        public async Task Terminal_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTerminal("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 1038);
        }

        [Theory]
        [InlineData("59Internet")]
        [InlineData("Unknown3")]
        public async Task If_Terminal_Is_Not_In_Valid_Range_It_Should_Throw_Exception(string terminal)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTerminal(terminal).BuildRequestAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse.Should().Contain("2113");
        }

        [Theory]
        [InlineData("Unknown")]
        [InlineData("Internet")]
        [InlineData("Kiosk")]
        [InlineData("Mobile")]
        [InlineData("Telephone")]
        [InlineData("Internal")]
        [InlineData("PayPal")]
        [InlineData("MobileWAP")]
        [InlineData("Pos")]
        [InlineData("PinPad")]
        [InlineData("ATM")]
        [InlineData("USSD")]
        [InlineData("InternetBank")]
        [InlineData("MobileSMS")]
        [InlineData("MobileBank")]
        [InlineData("PayPalSMS")]
        [InlineData("PayPalUSSD")]
        [InlineData("PayPalTV")]
        [InlineData("KioskCard")]
        [InlineData("MobileBankSMS")]
        [InlineData("MobileBankGPRS")]
        [InlineData("MobileGPRS")]
        [InlineData("PayPalTelephone")]
        [InlineData("Finix")]
        [InlineData("EpayPayPal")]
        public async Task Terminal_With_Valid_Value_Should_Pass_Validation(string terminal)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTerminal(terminal).BuildRequestAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        }
    }


}
