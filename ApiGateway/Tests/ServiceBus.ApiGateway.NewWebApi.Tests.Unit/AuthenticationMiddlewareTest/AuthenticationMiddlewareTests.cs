using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Authentication;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest.FixtureSetup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest
{
    public class AuthenticationMiddlewareTests
    {
        #region self call
        [Fact]
        public async Task If_HttpRequest_Is_SelfCall_Authenticate_Result_Is_True_Then_User_Identities__Should_Set_Properly()
        {
            var client = new ClientModelBuilder().Build();
            var moduleApiModel = new ModuleApiModelBuilder().WithEnableCaching(false).Build();
            var module = new ModuleModelBuilder().WithRequestModuleApi(moduleApiModel).Build();
            var requestResponse = new RequestResponseModelBuilder()
                                            .WithHttpRequestCallType(HttpRequestCallType.SelfCall)
                                            .WithClient(client)
                                            .WithModule(module)
                                            .Build();
            var sut = new AuthenticationMiddlewareWarpper(requestResponse);

            await sut.Invoke();

            sut.RequestContext.User.Identities.Should().HaveCountGreaterThan(0);
        }

        #endregion

        #region Original Call
        [Fact]
        public async void If_RequestSenderIp_Not_Match_With_Current_Client_Ip_Throw_Exception()
        {
            string _clientIp = ValidValues.Ip;
            var requestResponse = new RequestResponseModelBuilder().WithRequestSenderIp(_clientIp).WithSomeValidModuleModel().Build();
            IBackendCacheService cacheService = A.Fake<IBackendCacheService>();
            var authenticationMediator = new Mock<IAuthenticationMediator>();
            authenticationMediator.Setup(mediator => mediator
                                            .AuthenticateAsync(It.IsAny<RequestContext>(), It.IsAny<IRequestManager>(), It.IsAny<ILogger>()))
                                            .ReturnsAsync(new AuthenticateResultBuilder().BuildSuccess());
            A.CallTo(() => cacheService.GetClientByIpAsync(_clientIp)).Returns(new ClientModel() { Ips = new List<string> { ValidValues.Ip} });
            var sut = new AuthenticationMiddlewareWarpper(requestResponse);
            sut.RequestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();

            Func<Task> act = async () => await sut.Invoke(); 

            await act.Should().ThrowAsync<ServiceBusClientException>().Where(ex => ex.ExceptionMessage.UserMessage == ErrorMessages.ClientNotInValidRangeIp);

        }

        [Fact]
        public async void If_It_Does_Not_Set_Any_Ip_For_Client_Then_It_Should_Let_Request_To_Cross()
        {
            string _clientIp = ValidValues.Ip2;
            var requestResponse = new RequestResponseModelBuilder().WithRequestSenderIp(_clientIp).WithSomeValidModuleModel().Build();
            IBackendCacheService cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetClientByIpAsync(_clientIp)).Returns(new ClientModel() { Ips = new List<string> { ValidValues.Ip2 }});
           
            var sut = new AuthenticationMiddlewareWarpper(requestResponse);
            sut.Delegate = A.Fake<EsbRequestDelegate>();
            sut.RequestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();

            await sut.Invoke();

            A.CallTo(() => sut.Delegate(A<RequestContext>.Ignored)).MustHaveHappened(1, FakeItEasy.Times.Exactly);

        }

        [Fact]
        public async Task If_Authentication_Done_Successfully_Then_UserIdentities_Should_Set_Properly()
        {
            var authenticationMediator = new Mock<IAuthenticationMediator>();
            authenticationMediator.Setup(mediator => mediator
                                            .AuthenticateAsync(It.IsAny<RequestContext>(), It.IsAny<IRequestManager>(), It.IsAny<ILogger>()))
                                            .ReturnsAsync(new AuthenticateResultBuilder().BuildSuccess());

            var handlerFactory = new Mock<IAuthenticationHandlerFactory>();
            handlerFactory.Setup(factory => factory.CreateHandler(It.IsAny<string>())).Returns(authenticationMediator.Object);
            var sut = new AuthenticationMiddlewareWarpper();

            await sut.Invoke(handlerFactory.Object);

            sut.RequestContext.User.Identities.Should().HaveCountGreaterThan(0);
        }

        [Fact]
        public async Task If_Authentication_Done_Successfully_Then_requestResponseClientModel_Should_Set_Properly()
        {
            var authenticationMediator = new Mock<IAuthenticationMediator>();
            authenticationMediator.Setup(mediator => mediator
                                            .AuthenticateAsync(It.IsAny<RequestContext>(), It.IsAny<IRequestManager>(), It.IsAny<ILogger>()))
                                            .ReturnsAsync(new AuthenticateResultBuilder().BuildSuccess());

            var handlerFactory = new Mock<IAuthenticationHandlerFactory>();
            handlerFactory.Setup(factory => factory.CreateHandler(It.IsAny<string>())).Returns(authenticationMediator.Object);
            var sut = new AuthenticationMiddlewareWarpper();

            await sut.Invoke(handlerFactory.Object);
            
            var requestResponse = HelperMethods.GetRequestResponse(sut.RequestContext);
            requestResponse.Client.Should().NotBeNull().And.Subject.Should().BeOfType<ClientModel>();

        }

        [Fact]
        public async Task If_Authentication_Result_Is_Null_Then_It_Should_Throws_ServiceBusClientException()
        {
            var sut = new AuthenticationMiddlewareWarpper();

            var authenticationMediator = new Mock<IAuthenticationMediator>();
            authenticationMediator.Setup(mediator => mediator
                                    .AuthenticateAsync(It.IsAny<RequestContext>(), It.IsAny<IRequestManager>(), It.IsAny<ILogger>()))
                                    .ReturnsAsync(null as AuthenticateResult);

            var handlerFactory = new Mock<IAuthenticationHandlerFactory>();
            handlerFactory.Setup(handlerFactory => handlerFactory.CreateHandler(It.IsAny<string>())).Returns(authenticationMediator.Object);

            Func<Task> act = async () => await sut.Invoke(handlerFactory.Object);

            await act.Should().ThrowAsync<ServiceBusClientException>().Where(ex => ex.ExceptionMessage.UserMessage == ErrorMessages.AuthenticationFailed);
        }

        [Fact]
        public async Task If_Authentication_Result_Contains_ErrorMessage_And_ErrorCode_And_LogMessages_Then_It_Should_Throws_ClientException()
        {
            var errorCode = "someErrorCode";
            var logMessage = "someLogMessage";
            var errorMessage = "someErrorMessage";
            var failedAuthenticateResult = new AuthenticateResultBuilder().BuildFailed(errorMessage, errorCode, logMessage);

            var authenticationMediator = new Mock<IAuthenticationMediator>();
            authenticationMediator.Setup(mediator => mediator
                                    .AuthenticateAsync(It.IsAny<RequestContext>(), It.IsAny<IRequestManager>(), It.IsAny<ILogger>()))
                                    .ReturnsAsync(failedAuthenticateResult);

            var handlerFactory = new Mock<IAuthenticationHandlerFactory>();
            handlerFactory.Setup(handlerFactory => handlerFactory.CreateHandler(It.IsAny<string>())).Returns(authenticationMediator.Object);

            var sut = new AuthenticationMiddlewareWarpper();

            Func<Task> act = async () => await sut.Invoke(handlerFactory.Object);

            await act.Should().ThrowAsync<ClientException>().Where(ex =>
                        ex.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized &&
                        ex.ExceptionMessage.ErrorCode == errorCode &&
                        ex.ExceptionMessage.LogMessage == logMessage &&
                        ex.ExceptionMessage.UserMessage == errorMessage);
        }

        [Fact]
        public async Task If_chosen_Authentication_Is_Invalid_Then_It_Should_Throws_MediatorException()
        {
            var sut = new AuthenticationMiddlewareWarpper();
            
            Func<Task> act = async () => await sut.Invoke(FakeAuthenticationHandlerFactory.Create());

            await act.Should().ThrowAsync<MediatorException>().Where(ex => ex.RsCode == ValidValues.InvalidAuthenticationTypeRsCode);
        }

        [Fact]
        public async Task EsbRequestDelegate_Should_Be_Called()
        {
            IBackendCacheService cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetClientByIpAsync(ValidValues.Ip2)).Returns(new ClientModel() { Ips = new List<string> { ValidValues.Ip2 } });
            var sut = new AuthenticationMiddlewareWarpper();
            sut.RequestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            sut.Delegate = A.Fake<EsbRequestDelegate>();

            await sut.Invoke();

            A.CallTo(() => sut.Delegate(A<RequestContext>.Ignored)).MustHaveHappened(1, FakeItEasy.Times.Exactly);
        }

        #endregion
        //todo: set memcache - integration test

        //var cache = await SetMemCache(ValidValues.PathMediator_NoAuth);
        //private IMemoryCache GetSystemUnderTest()
        //{
        //    var services = new ServiceCollection();
        //    services.AddMemoryCache();
        //    var serviceProvider = services.BuildServiceProvider();

        //    var memoryCache = serviceProvider.GetService<IMemoryCache>();
        //    return memoryCache;
        //}

        //private async Task<IMemoryCache> SetMemCache(string MediatorPath)
        //{
        //    var memCache = GetSystemUnderTest();

        //    var dll = Assembly.Load(await File.ReadAllBytesAsync(MediatorPath));

        //    var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name == typeof(IBaseMediator).Name));
        //    if (type != null)
        //    {
        //        memCache.Set(Path.GetFileNameWithoutExtension(MediatorPath).ToUpper(), Activator.CreateInstance(type));
        //    }

        //    return memCache;
        //}

        //todo: integration test
        //claims should available => apiKey, clientID

    }
}
