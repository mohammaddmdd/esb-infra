using FakeItEasy;
using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RequestResponseInterceptTest
{
    public class RequestResponseInterceptMiddlewareTests : IClassFixture<RequestmanagerOptionsFixture>
    {
        private readonly RequestResponseModelBuilder _requestResponseModelBuilder;
        public RequestResponseInterceptMiddlewareTests() 
        {
            _requestResponseModelBuilder = new RequestResponseModelBuilder();
        }

        [Fact]
        public async Task If_EsbResponseMessage_Is_Null_Then_OutComingHttpResponseBody_Should_Fill_With_Context_Response_Body()
        {
            var requestResponse = _requestResponseModelBuilder
                                    .WithEsbResponseMessage(null)
                                    .WithResponseBody(ValidValues.SuccessResponseBodyWithoutResultData)
                                    .Build();
            var sutWrapper = new RequestResponseInterceptMiddlewareWrapper(requestResponse);

            await sutWrapper.InvokeSut();

            var requestRespons = sutWrapper.GetRequestResponse();
            requestRespons.OutComingHttpResponseBody.Should().NotBeNull().And.Subject.Should().Be(ValidValues.SuccessResponseBodyWithoutResultData);
        }

        [Fact]
        public async Task If_EsbResponseMessage_IsNotNull_Then_OutComingHttpResponseBody_Should_Fill_With_EsbResponseMessage_Content()
        {
            var requestResponse = _requestResponseModelBuilder
                                    .WithSubscriptionApi(null)
                                    .WithResponseBody(ValidValues.SuccessResponseBodyWithoutResultData)
                                    .Build();
            var sutWrapper = new RequestResponseInterceptMiddlewareWrapper(requestResponse);

            await sutWrapper.InvokeSut();

            var requestRespons = sutWrapper.GetRequestResponse();
            requestRespons.OutComingHttpResponseBody.Should().NotBeNull().And.Contain(ValidValues.SuccessResponseBodyWithoutResultData);
        }

        [Fact]
        public async Task If_EsbResponseMessage_IsNotNull_Then_Cilent_Response_Should_Set()
        {
            var requestResponse = _requestResponseModelBuilder.WithSubscriptionApi(null).Build();
            var sutWrapper = new RequestResponseInterceptMiddlewareWrapper(requestResponse);

            await sutWrapper.InvokeSut();

            ResponseComparator.IsEqual(sutWrapper.GetRequestContext().Response, ValidValues.GetValidSuccessResponse()).Should().BeTrue();
        }

        [Fact]
        public async Task If_HttpRequestCallType_Is_SelfCall_Then_One_Message_Should_Send_To_Queue()
        {
            var requestResponse = _requestResponseModelBuilder.WithHttpRequestCallType(HttpRequestCallType.SelfCall).Build();
            var sutWrapper = new RequestResponseInterceptMiddlewareWrapper(requestResponse);

            await sutWrapper.InvokeSut();

            A.CallTo(() => sutWrapper.GetRequestManager().SendingTrxToQueue(A<IQueueSendTrxMessage>.That.IsInstanceOf(typeof(IQueueSendTrxMessage))))
                                         .MustHaveHappened(1, Times.Exactly);
        }

        //todo???
        //[Fact]
        //public async Task If_HttpRequestCallType_Is_SelfCall_And_Rsponse_Has_Not_ResultData_Then_It_Should_Fill_Result_Data()
        //{
        //    var sut = BuildSut();

        //    var requestResponse = _requestResponseModelBuilder
        //                            .WithResponseBody(ValidValues.SuccessResponseBodyWithoutResultData)
        //                            .WithHttpRequestCallType(HttpRequestCallType.SelfCall)
        //                            .Build();

        //    var requestContext = await Invoke(sut, requestResponse);

        //}

    }
}
