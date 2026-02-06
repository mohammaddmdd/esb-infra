using FakeItEasy;
using FluentAssertions;
using Infrastructures.CircuitBreaker;
using Infrastructures.CircuitBreaker.Infra.Configs;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RoutingTest.FixtureSetup;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RoutingTest
{
    public class RoutingMiddlewareTests
    {
        private readonly RequestManagerOptionsBuilder _requestManagerOptionsBuilder;

        public RoutingMiddlewareTests()
        {
            _requestManagerOptionsBuilder = new RequestManagerOptionsBuilder();
        }

         
        [Fact]
        public async Task if_request_is_SelfCall_then_ModuleModel_should_be_null()
        {
            var requestManager = new RequestManagerBuilder()
                                    .WithBaseContext(DbContextProviderProvider.CreateAndSetup())
                                    .Build();

            SystemSettings.RequestManagerOptions = _requestManagerOptionsBuilder.Build();

            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder.WithHttpRequestCallType(HttpRequestCallType.SelfCall);
            
            await sut.InvokeSutAsync();

            var requestRespons = HelperMethods.GetRequestResponse(sut.RequestContext);
            requestRespons.Module.Should().BeNull();
        }

         
        [Fact]
        public async void if_check_routing_have_not_module_section_then_throw_exception()
        {
            //arrange
            var requestManager = new RequestManagerBuilder().Build();
            
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder.WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/"));

            //act
            Func<Task> action = () => sut.InvokeSutAsync();

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Module not found For ModuleSection:");
        }

         
        [Fact]
        public async void if_Request_ContentType_Not_Contain_Xml_Keyword_Or_Request_Header_is_Not_Contain_SoapAction_Then_RequestType_Should_Set_As_Restful()
        {
            //arrange
            var moduleModel = new ModuleModel { RequestModuleApi = new ModuleApiModel { } };
            var cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"));

            //act
            await sut.InvokeSutAsync();

            //assertion
            var result = HelperMethods.GetRequestResponse(sut.RequestContext);
            result.Module.Should().Be(moduleModel);
            result.RequestType.Should().Be("Restful");
        }

         
        [Fact]
        public async void if_Request_Header_Contains_SoapAction_Then_RequestType_Should_Set_As_Soap()
        {
            //arrange
            string soapActionName = "myAction";
            var moduleModel = new ModuleModel { RequestModuleApi = new ModuleApiModel { } };
            var cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", soapActionName, "Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
           
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"));

            sut.RequestContextBuilder.WithRequestHeaders("SOAPAction", soapActionName);

            //act
            await sut.InvokeSutAsync();

            //assertion
            var result = HelperMethods.GetRequestResponse(sut.RequestContext);
            result.Module.Should().Be(moduleModel);
            result.RequestType.Should().Be("Soap");
        }

         
        [Fact]
        public async void if_Request_ContentType_Contains_Xml_Keyword_Then_RequestType_Should_Set_As_Soap()
        {
            //arrange
            string soapActionName = "myAction";
            var moduleModel = new ModuleModel { RequestModuleApi = new ModuleApiModel { } };
            var cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", soapActionName, "Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var bodyBytes = Encoding.ASCII.GetBytes($"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ws='http://ws.sepah.com/'><soapenv:Header/><soapenv:Body><ws:{soapActionName}></ws:{soapActionName}></soapenv:Body></soapenv:Envelope>");

            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .WithRequestBodyBytes(bodyBytes);
            sut.RequestContextBuilder.WithRequestContentType("application/xml");

            //act
            await sut.InvokeSutAsync();

            //assertion
            var result = HelperMethods.GetRequestResponse(sut.RequestContext);
            result.Module.Should().Be(moduleModel);
            result.RequestType.Should().Be("Soap");
        }

         
        [Fact]
        public async void if_FetchedUp_Module_Not_Contain_RequestModuleApi_Then_It_Should_Throws_Exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            var moduleModel = new ModuleModel { RequestModuleApi = null };
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build(); 

            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"));

            //act
            Func<Task> action = () => sut.InvokeSutAsync();

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Not found ModuleApi for url(Module/Service)");
        }

        [Fact]
        public async void if_Can_Not_Find_Module_Then_It_Shuld_Throws_Exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(null).Build(); 
           
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"));

            //act
            Func<Task> action = () => sut.InvokeSutAsync();

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Module not found For ModuleSection:Module");
        }

        [Fact]
        public async void If_It_Find_Module_But_Module_Not_Contain_ModuleApi_Then_It_Should_Considered_As_ModuleNotFound_And_Thorw_Exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            ModuleModel moduleModelDb = new ModuleModel { ModuleApis = null };

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(moduleModelDb).Build();
            
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"));

            //act
            Func<Task> action = () => sut.InvokeSutAsync();

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Module not found For ModuleSection:Module");
        }

        [Fact]
        public async void If_FetchedUp_Module_Not_Contain_ModuleEndPoints_Then_It_Should_Considered_As_ModuleNotFound_And_Thorw_Exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            ModuleModel moduleModelDb = new ModuleModel
            {
                ModuleApis = new List<ModuleApiModel> { new ModuleApiModel {
                    MethodType = HttpMethodType.Post,
                    ApiUrl="Service",
                    IsActive=true
                } },
                ModuleEndPoints = new List<ModuleEndPointModel> { }
            };

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(moduleModelDb).Build();
            
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"));

            //act
            Func<Task> action = () => sut.InvokeSutAsync();

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Not found ModuleApi for url(Module/Service)");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_request_type_is_rest_and_module_end_point_is_ok()
        {
            //arrange
            var dbContext = A.Dummy<BaseContext>();
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            ModuleModel moduleModelDb = new ModuleModel
            {
                ModuleApis = new List<ModuleApiModel> { new ModuleApiModel {
                    MethodType=Core.Business.Enums.HttpMethodType.Post,
                    ApiUrl="Service",
                    IsActive=true
                } },
                ModuleEndPoints = new List<ModuleEndPointModel> { new ModuleEndPointModel {
                    Id = 1,
                    Url = "http://localhost:12000/"
                } }
            };

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(moduleModelDb).Build();

            var uri = "http://localhost:12000/Module/Service";
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri(uri));

            //act
            await sut.InvokeSutAsync();

            //assertion
            var result = HelperMethods.GetRequestResponse(sut.RequestContext);
            result.Should().NotBeNull();
            result.Module.Should().NotBeNull();
            result.Module.ModuleEndPoints.Should().NotBeNull();
            result.Module.ModuleEndPoints.Should().HaveCount(1);
            result.Module.ModuleEndPoints[0].Id.Should().Be(1);
            result.Module.ModuleEndPoints[0].Url.Should().Be("http://localhost:12000/");
            result.Module.ModuleType.Should().Be(Core.Business.Enums.ModuleType.Restful);
            result.Module.RequestModuleApi.Should().NotBeNull();
            result.Module.RequestModuleApi.ApiUrl.Should().Be("Service");
            result.Module.RequestModuleApi.MethodType.Should().Be(HttpMethodType.Post);
            result.RequestUrl.Should().Be(sut.RequestResponse.RequestUrl);
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_request_type_is_soap_and_module_end_point_is_ok()
        {
            //arrange
            string soapActionName = "myAction";
            var dbContext = A.Dummy<BaseContext>();
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", soapActionName, "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            ModuleModel moduleModelDb = new ModuleModel
            {
                ModuleApis = new List<ModuleApiModel> { new ModuleApiModel {
                    SoapAction="http://tempuri.org/IWCFService/myaction",
                    MethodType=Core.Business.Enums.HttpMethodType.Post,
                    IsActive=true
                } },
                ModuleEndPoints = new List<ModuleEndPointModel> { new ModuleEndPointModel {
                    Id = 1,
                    Url = "http://localhost:12000/"
                } }
            };

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(moduleModelDb).Build();

            var uri = "http://localhost:12000/Module/Service";
            RoutingMiddlewareWrapper sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri(uri));
            sut.RequestContextBuilder.WithRequestHeaders("SOAPAction", soapActionName);

            //act
            await sut.InvokeSutAsync();

            //assertion
            var result = HelperMethods.GetRequestResponse(sut.RequestContext);
            result.RequestType.Should().Be("Soap");
            result.Should().NotBeNull();
            result.Module.Should().NotBeNull();
            result.Module.ModuleEndPoints.Should().NotBeNull();
            result.Module.ModuleEndPoints.Should().HaveCount(1);
            result.Module.ModuleEndPoints[0].Id.Should().Be(1);
            result.Module.ModuleEndPoints[0].Url.Should().Be("http://localhost:12000/");
            result.Module.RequestModuleApi.Should().NotBeNull();
            result.Module.RequestModuleApi.SoapAction.Should().Be("http://tempuri.org/IWCFService/myaction");
            result.Module.RequestModuleApi.MethodType.Should().Be(Core.Business.Enums.HttpMethodType.Post);
            result.Module.RequestModuleApi.RequestSoapAction.Should().Be(soapActionName);
            result.RequestUrl.Should().Be($"{sut.RequestResponse.RequestUrl}");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_request_type_is_xml_content_type_and_module_end_point_is_ok()
        {
            //arrange
            string soapActionName = "myAction";
            var dbContext = A.Dummy<BaseContext>();
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", soapActionName, "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            ModuleModel moduleModelDb = new ModuleModel
            {
                ModuleApis = new List<ModuleApiModel> { new ModuleApiModel {
                    SoapAction="http://tempuri.org/IWCFService/myaction",
                    MethodType=Core.Business.Enums.HttpMethodType.Post,
                    IsActive=true
                } },
                ModuleEndPoints = new List<ModuleEndPointModel> { new ModuleEndPointModel {
                    Id = 1,
                    Url = "http://localhost:12000/"
                } }
            };

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(moduleModelDb).Build();
            
            var bodyBytes = Encoding.ASCII.GetBytes($"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ws='http://ws.sepah.com/'><soapenv:Header/><soapenv:Body><ws:{soapActionName}></ws:{soapActionName}></soapenv:Body></soapenv:Envelope>");

            var uri = "http://localhost:12000/Module/Service";
            var sut = new RoutingMiddlewareWrapper(requestManager);
            sut.RequestResponseModelBuilder
                .WithHttpRequestCallType(HttpRequestCallType.OriginalCall)
                .WithRequestUri(new Uri(uri))
                .WithRequestBodyBytes(bodyBytes);
            sut.RequestContextBuilder.WithRequestContentType("application/xml");
            //act
            await sut.InvokeSutAsync();

            //assertion
            var result = HelperMethods.GetRequestResponse(sut.RequestContext);
            result.RequestType.Should().Be("Soap");
            result.Should().NotBeNull();
            result.Module.Should().NotBeNull();
            result.Module.ModuleEndPoints.Should().NotBeNull();
            result.Module.ModuleEndPoints.Should().HaveCount(1);
            result.Module.ModuleEndPoints[0].Id.Should().Be(1);
            result.Module.ModuleEndPoints[0].Url.Should().Be("http://localhost:12000/");
            result.Module.RequestModuleApi.Should().NotBeNull();
            result.Module.RequestModuleApi.SoapAction.Should().Be("http://tempuri.org/IWCFService/myaction");
            result.Module.RequestModuleApi.MethodType.Should().Be(Core.Business.Enums.HttpMethodType.Post);
            result.Module.RequestModuleApi.RequestSoapAction.Should().Be(soapActionName);
            result.RequestUrl.Should().Be($"{sut.RequestResponse.RequestUrl}");
        }



        //[Fact]
        //public async Task If_Request_Is_OriginalCall_Then_Set_ModuleModel()
        //{
        //    RoutingMiddleware sut = BuildSut();

        //    var requestManager = RequestManagerFactory.Create(DbContextProviderProvider.CreateAndSetup());

        //    var requestContext = _requestContext.WithRequestResponseModel(
        //        _requestResponseModelBuilder.Build()).BuildDefult();

        //    SystemSettings.RequestManagerOptions = _requestManagerOptionsBuilder.Build();

        //    await sut.InvokeAsync(requestContext, requestManager);

        //    var requestRespons = GetRequestResponse(requestContext);

        //    requestRespons.Module.Should().NotBeNull().And.BeOfType<ModuleModel>();
        //}
        #region private method

        private static RoutingMiddleware BuildSut()
        {
            var logger = MockLogger.Initialize<RoutingMiddleware>();
            var requestDelegate = new EsbRequestDelegate((innerContext) => Task.FromResult(0));
            var sut = new RoutingMiddleware(requestDelegate, A.Fake<IApiCircuitBreakerProtectorFactory>());
            return sut;
        }


        #endregion
    }
}
