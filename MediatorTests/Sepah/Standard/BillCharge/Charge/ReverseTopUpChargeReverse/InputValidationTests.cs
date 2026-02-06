using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse.Builders;
using MediatorTests.Sepah.Standard.BillCharge.Charge.SharedHelpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.Charging.TopUpChargeReverse;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse
{
    public class InputValidationTests : MediatorInitializer<Mediator.Charging.TopUpChargeReverse.Mediator>
    {
        #region properties & constructors
        
        private RequestBuilder _requestBuilder;
        public InputValidationTests()
        {
            _requestBuilder = new RequestBuilder();
            PrerequisiteProvider.PrepareDispatcher(RequestManager, DispatcherMessage);
        }

        #endregion


        [Fact]
        public void Guid_Is_Required_In_RequestModel()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithGuid(string.Empty).BuildAsBytes();

            Mediator.Invoking(async mediator => await mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService))
                .Should()
                .Throw<MediatorException>();
        }

        [Fact]
        public void ReferenceNo_Is_Required_In_RequestModel()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithReferenceNo(string.Empty).BuildAsBytes();

            Mediator.Invoking(async mediator => await mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService))
                .Should()
                .Throw<MediatorException>();
        }

        [Fact]
        public void TraceNo_Is_Required_In_RequestModel()
        {
            DispatcherMessage.BodyBytes = _requestBuilder.WithTraceNo(string.Empty).BuildAsBytes();

            Mediator.Invoking(async mediator => await mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService))
                .Should()
                .Throw<MediatorException>();
        }

    }
}
