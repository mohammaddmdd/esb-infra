using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using FakeItEasy;
using ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RequestResponseInterceptTest;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.MustRunSequential
{
    public  class RequestResponseInterceptMiddlewareTests
    {
        private readonly RequestResponseModelBuilder _requestResponseModelBuilder;

        public RequestResponseInterceptMiddlewareTests()
        {
            _requestResponseModelBuilder = new RequestResponseModelBuilder();
        }

        [Fact]
        public async Task If_HttpRequestCallType_Is_OriginalCall_And_CheckThrottleLimitations_Is_True_Then_It_Should_Calculate_Throttle()
        {
            SystemSettings.RequestManagerOptions = new RequestManagerOptionsBuilder().WithCheckThrottleLimitations(true).Build();

            var requestResponse = _requestResponseModelBuilder
                                        .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                                        .Build();
            var sutWrapper = new RequestResponseInterceptMiddlewareWrapper(requestResponse);

            await sutWrapper.InvokeSut();

            A.CallTo(() => sutWrapper.GetIncrementThrottleHandler().HandleAsync(A<RequestResponseModel>.That.IsInstanceOf(typeof(RequestResponseModel))))
                                         .MustHaveHappened(1, FakeItEasy.Times.Exactly);
        }


    }
}
