using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using FluentAssertions;

namespace MediatorTests.Sepah.Standard.Switch.PaymentReportWithCardAuth
{
    public class InputValidation_TypeRulesTests : MediatorInitializer<Mediator.Switch.PaymentReportWithCardAuth.Mediator>
    {
        #region properties & constructors
        private readonly RequestBuilder _requestBuilder;

        public InputValidation_TypeRulesTests()
        {
            _requestBuilder = new RequestBuilder();
        }
        #endregion

        [Fact]
        public async Task Type_Is_Required()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithType("").BuildRequestAsBytes();
            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 2114);

        }

        [Theory]
        [InlineData("1002")]
        [InlineData("1011")]
        [InlineData("1001")]
        [InlineData("1005")]
        [InlineData("1013")]
        public async Task Type_Shoulb_Be_In_Valid_Range(string type)
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithType(type).BuildRequestAsBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        }

        [Fact]
        public async Task If_Type_Valuse_Is_Invalid_Then_Exception_RsCode_Should_Be_2114()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithType("1000").BuildRequestAsBytes();

            var ex = await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            ex.ErrorList.Should().Contain(expected => expected.Code == 2114);
        }

    }


}
