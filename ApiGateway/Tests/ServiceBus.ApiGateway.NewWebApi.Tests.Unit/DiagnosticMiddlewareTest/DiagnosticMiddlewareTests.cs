using Moq;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using System.Text;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using FakeItEasy;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.DiagnosticMiddlewareTest
{
    //todo : incomplete coverage , AddRequestLogAsync method has not any test
    public class DiagnosticMiddlewareTests
    {

        [Fact]
        public async Task If_Header_Not_Contain_RequestGUID_Key_Then_This_Key_And_Value_Should_Added_To_It()
        {
            var requestContext = new RequestContextBuilder().BuildRaw();
            var sutWrapper = new DiagnosticMiddlewareWrapper(requestContext);

            await sutWrapper.InvokeSut();

            requestContext.Request.Headers.Should().ContainKey("RequestGUID");
            requestContext.Request.Headers["RequestGUID"].Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task If_Context_Contain_SpecialToken_And_It_Is_Not_Equal_To_EsbSymmetricKey_It_Should_Create_FailedResponse_For_SelfCall()
        {
             var requestContext = new RequestContextBuilder()
                .WithRequestHeaders("AsyncRequestSpecialToken", InvalidValues.EsbSymmetricKey)
                .WithRequestContentType(ValidValues.JSonContentType)
                .BuildRaw();
            var sutWrapper = new DiagnosticMiddlewareWrapper(requestContext);

            SetupRequestManager(sutWrapper.RequestManager);

            await sutWrapper.InvokeSut();

            ContextResponseComparator.IsSetAsFailed(requestContext).Should().BeTrue();
        }

        [Fact]
        public async Task If_Context_Not_Contain_SpecialToken_Then_It_Is_OriginalCall_And_It_Should_Set_RequestResponse_As_OriginalCall()
        {
            var requestContext = new RequestContextBuilder().BuildRaw();
            var sutWrapper = new DiagnosticMiddlewareWrapper(requestContext);

            await sutWrapper.InvokeSut();

            var hasValue = requestContext.Request.RequestContext.Items.TryGetValue("EsbRequestResponse", out var requestResponse);
            hasValue.Should().BeTrue();
            requestResponse.Should().BeOfType<RequestResponseModel>();
        }

        [Fact]
        public async Task If_Context_Contain_SpecialToken_And_It_Equals_To_EsbSymmetricKey_Then_It_Is_Self_Call_And_If_RequestContextItems_Has_Not_Contains_AnyThing_Then_It_Should_Create_FailedResponse()
        {
            var requestContext = new RequestContextBuilder()
                .WithRequestHeaders("AsyncRequestSpecialToken", ValidValues.EsbSymmetricKey)
                .WithRequestContentType(ValidValues.JSonContentType)
                .BuildRaw();
            var sutWrapper = new DiagnosticMiddlewareWrapper(requestContext);
            SetupRequestManager(sutWrapper.RequestManager);

            await sutWrapper.InvokeSut();

            ContextResponseComparator.IsSetAsFailed(requestContext).Should().BeTrue();
        }

        [Fact]
        public async Task If_It_Is_Self_Call_And_RequestId_And_Its_Encrypted_Not_Match_Then_It_Should_Throw_Exception()
        {
            var unmatchedRequestId = Guid.NewGuid().ToString();
            var requestResponseModel = new RequestResponseModelBuilder()
                                        .WithRequestId(unmatchedRequestId)
                                        .WithAsyncPattern(ValidValues.EncryptedRequestIdWithEsbSymetricKey)
                                        .Build();

            var requestContext = new RequestContextBuilder()
                .WithRequestResponseModel(requestResponseModel)
                .WithRequestHeaders("AsyncRequestSpecialToken", ValidValues.EsbSymmetricKey)
                .WithRequestContentType(ValidValues.JSonContentType)
                .WithAddingItem("BodyBytes", Encoding.UTF8.GetBytes("BodyBytes"))
                .BuildDefult();

            var sutWrapper = new DiagnosticMiddlewareWrapper(requestContext);
            SetupRequestManager(sutWrapper.RequestManager);

            await sutWrapper.InvokeSut();

            ContextResponseComparator.IsSetAsFailed(requestContext).Should().BeTrue();
        }

        [Fact]
        public async Task If_It_Is_Self_Call_And_RequestId_And_Its_Encrypted_Match_Then_It_Should_Set_RequestResponseHttpRequestCallType_As_SelfCall()
        {
           
            var requestResponseModelBuilder = new RequestResponseModelBuilder()
                .WithRequestId(ValidValues.RequestId)
                .WithAsyncPattern(ValidValues.EncryptedRequestIdWithEsbSymetricKey);
            var requestContext = new RequestContextBuilder(requestResponseModelBuilder)
                .WithRequestHeaders("AsyncRequestSpecialToken", ValidValues.EsbSymmetricKey)
                .WithRequestContentType(ValidValues.JSonContentType)
                .WithAddingItem("BodyBytes", Encoding.UTF8.GetBytes("BodyBytes"))
                .BuildDefult();

            var sutWrapper = new DiagnosticMiddlewareWrapper(requestContext);
            SetupRequestManager(sutWrapper.RequestManager);

            await sutWrapper.InvokeSut();

            var requestresponse = HelperMethods.GetRequestResponse(requestContext);
            requestresponse.HttpRequestCallType.Should().Be(HttpRequestCallType.SelfCall);
        }

        private void SetupRequestManager(IRequestManager requestManager)
        {
            A.CallTo(() => requestManager
                            .GetResultMessageByTitle("AuthenticationFailed"))
                            .Returns(Task.FromResult(new Message { Title = "AuthenticationFailed", RsCode = 815 }));
        }

        

        //[Fact]
        //public async Task If_Request_Is_OriginalCall_Then_Logger_Should_Register_Start_And_End_Of_Call()
        //{
        //    DiagnosticMiddleware sut = BuildSut();
        //    var requestManager = new Mock<IRequestManager>().Object;
        //    var requestContext = new RequestContextBuilder().BuildRaw();
        //    var clientIpUtil = BuildClientIpUtil(requestContext);

        //    //var logger = new Logger();


        //    //_logger.RequestStart("", "", "", "", "", "")
        //    await sut.InvokeAsync(requestContext, clientIpUtil, requestManager);

        //    //Isolate.WhenCalled(() => _logger.RequestStart("", "", "", "", "", "")).

        //    //A.CallTo(() => _logger.RequestStart(A<string>.Ignored, A<string>.Ignored, A<string>.Ignored, A<string>.Ignored, A<string>.Ignored, A<string>.Ignored))
        //    //                      .MustHaveHappened(1, FakeItEasy.Times.Exactly);

        //    //A.CallTo(() => _logger.RequestEnd(A<long>.Ignored, A<string>.Ignored, A<RequestResponseModel>.Ignored, A<int?>.Ignored))
        //    //                     .MustHaveHappened(1, FakeItEasy.Times.Exactly);

        //}

        //todo
        //[Fact]
        //public async Task If_Request_Is_SelfCall_Then_Logger_Should_Register_Start_And_End_Of_Call()
        //{

        //}
    }
}

