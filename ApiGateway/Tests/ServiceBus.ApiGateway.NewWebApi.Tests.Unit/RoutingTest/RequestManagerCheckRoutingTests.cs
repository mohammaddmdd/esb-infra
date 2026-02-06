using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RoutingTest
{
    public class RequestManagerCheckRoutingTests
    {
        private readonly RequestContextBuilder _requestContext;
        private readonly RequestResponseModelBuilder _requestResponseModelBuilder;
        private readonly ILogger _logger = MockLogger.Initialize<RoutingMiddleware>();

        public RequestManagerCheckRoutingTests()
        {
            _requestContext = new RequestContextBuilder();
            _requestResponseModelBuilder = new RequestResponseModelBuilder();
        }


        [Fact]
        public async void if_request_type_equal_xml_then_module_action_type_must_be_soap()
        {
            //arrange
            var requestContext = _requestContext
                .WithRequestResponseModel(
                    _requestResponseModelBuilder
                    .Build()
                )
                .WithRequestContentType("xml")
                .BuildDefult();

            //act
            var requestAction = ModuleActionFactory.Build(requestContext, _logger);

            //assertion
            var isEqualType = requestAction is SoapModuleAction;
            isEqualType.Should().Be(true);
        }


        [Fact]
        public async void if_request_type_equal_SOAPAction_then_module_action_type_must_be_soap()
        {
            //arrange
            var requestContext = _requestContext
                .WithRequestResponseModel(
                    _requestResponseModelBuilder
                    .Build()
                )
                .WithRequestHeaders("SOAPAction", "")
                .BuildDefult();

            //act
            var requestAction = ModuleActionFactory.Build(requestContext, _logger);

            //assertion
            var isEqualType = requestAction is SoapModuleAction;
            isEqualType.Should().Be(true);
        }

        [Fact]
        public async void if_request_type_equal_rest_or_not_soap_then_module_action_type_must_be_rest()
        {
            //arrange
            var requestContext = _requestContext
                .WithRequestResponseModel(
                    _requestResponseModelBuilder
                    .Build()
                )
                .WithRequestContentType("application/json")
                .BuildDefult();

            //act
            var requestAction = ModuleActionFactory.Build(requestContext, _logger);

            //assertion
            var isEqualType = requestAction is RestModuleAction;
            isEqualType.Should().Be(true);
        }

        [Fact]
        public async void if_request_type_not_equal_rest_and_soap_then_module_action_type_must_be_rest()
        {
            //arrange
            var requestContext = _requestContext
                .WithRequestResponseModel(
                    _requestResponseModelBuilder
                    .Build()
                )
                .WithRequestContentType("")
                .BuildDefult();

            //act
            var requestAction = ModuleActionFactory.Build(requestContext, _logger);


            //assertion
            var isEqualType = requestAction is RestModuleAction;
            isEqualType.Should().Be(true);
        }

        [Fact]
        public async void if_module_action_is_soap_then_return_module_and_path()
        {
            //arrange
            var uri = new Uri("http://192.168.1.1/Module/Service/");
            IModuleAction moduleAction = new SoapModuleAction();

            //act
            (string moduleSection, string absolutePath) = moduleAction.GetSectionAndPath(uri);

            //assertion
            moduleSection.Should().Be("Module/Service");
            absolutePath.Should().Be("Module/Service");
        }

        [Fact]
        public async void if_module_action_is_sync_rest_then_return_module_and_path()
        {
            //arrange
            var uri = new Uri("http://localhost:12000/Module/Service/");
            IModuleAction moduleAction = new RestModuleAction();

            //act
            (string moduleSection, string absolutePath) = moduleAction.GetSectionAndPath(uri);

            //assertion
            moduleSection.Should().Be("Module");
            absolutePath.Should().Be("Module/Service");
        }

        [Fact]
        public async void if_module_action_is_async_rest_then_return_module_and_path()
        {
            //arrange
            var uri = new Uri("http://localhost:12000/async/Module/Service/");
            IModuleAction moduleAction = new RestModuleAction();

            //act
            (string moduleSection, string absolutePath) = moduleAction.GetSectionAndPath(uri);

            //assertion
            moduleSection.Should().Be("Module");
            absolutePath.Should().Be("Module/Service");
        }

        [Fact]
        public async void if_check_routing_have_not_module_section_then_throw_exception()
        {
            //arrange
            var requestManager = new RequestManagerBuilder().Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            Func<Task> action = () => requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            //todo: assert inner excption.. 
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Module not found For ModuleSection:");
        }

        [Fact]
        public async void if_have_absolute_url_and_soap_action_then_get_cache_key()
        {
            //arrange
            string absolutePath = "ABs";
            string soapAction = "SoAp";

            //act
            var key = CacheKeys.ModulePerApi(absolutePath, soapAction);

            //assertion
            key.Should().Be($"ModulePerApi:{absolutePath.ToLower()}:{soapAction.ToLower()}");
        }

        [Fact]
        public async void if_have_absolute_url_and_have_not_soap_action_then_get_cache_key()
        {
            //arrange
            string absolutePath = "ABs";

            //act
            var key = CacheKeys.ModulePerApi(absolutePath, "");

            //assertion
            key.Should().Be($"ModulePerApi:{absolutePath.ToLower()}");
        }

        [Fact]
        public async void when_get_module_per_api_without_soap_action_from_cache_and_return_success_value()
        {
            //arrange
            var moduleModel = new ModuleModel { RequestModuleApi = new ModuleApiModel { } };
            var cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            var result = await requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            result.Should().Be(moduleModel);
            requestResponseModel.RequestType.Should().Be("Restful");
        }

        [Fact]
        public async void when_get_module_per_api_with_soap_action_from_cache_and_return_success_value()
        {
            //arrange
            string soapActionName = "myaction";
            var moduleModel = new ModuleModel { RequestModuleApi = new ModuleApiModel { } };
            var cacheService = A.Fake<IBackendCacheService>();
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", soapActionName, "Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).WithRequestHeaders("SOAPAction", soapActionName).BuildDefult();

            //act
            var result = await requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            result.Should().Be(moduleModel);
            requestResponseModel.RequestType.Should().Be("Soap");
        }

        [Fact]
        public async void when_get_module_per_api_with_xml_content_type_from_cache_and_return_success_value()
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

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .WithRequestBodyBytes(bodyBytes)
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).WithRequestContentType("application/xml").BuildDefult();

            //act
            var result = await requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            result.Should().Be(moduleModel);
            requestResponseModel.RequestType.Should().Be("Soap");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_and_return_not_null_and_request_module_api_is_null_then_throw_exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            var moduleModel = new ModuleModel { RequestModuleApi = null };
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "","Module"))
                .Returns(Task.FromResult(moduleModel));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            Func<Task> action = () => requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Not found ModuleApi for url(Module/Service)");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_then_get_data_from_dbcontext_is_null_then_throw_exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            ModuleModel moduleModelDb = null;

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            Func<Task> action = () => requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Module not found For ModuleSection:Module");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_module_api_is_null_then_return_null_and_throw_exception()
        {
            //arrange
            var cacheService = A.Fake<IBackendCacheService>();
            ModuleModel moduleModelcache = null;
            A.CallTo(() => cacheService.GetModulePerApiAsync("Module/Service", "", "Module"))
                .Returns(Task.FromResult(moduleModelcache));

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            Func<Task> action = () => requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Module not found For ModuleSection:Module");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_request_type_is_rest_and_module_endPoint_is_empty_then_throw_exception()
        {
            //arrange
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
                ModuleEndPoints = new List<ModuleEndPointModel> { }
            };

            var requestManager = new RequestManagerBuilder().WithBackendCacheService(cacheService).WithModuleModel(moduleModelDb).Build();
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            Func<Task> action = () => requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            await action.Should().ThrowAsync<ServiceBusClientException>().WithMessage("Not found ModuleApi for url(Module/Service)");
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_request_type_is_rest_and_module_end_point_is_ok()
        {
            //arrange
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
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).BuildDefult();

            //act
            var sut = await requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            sut.Should().NotBeNull();
            sut.ModuleEndPoints.Should().NotBeNull();
            sut.ModuleEndPoints.Should().HaveCount(1);
            sut.ModuleEndPoints[0].Id.Should().Be(1);
            sut.ModuleEndPoints[0].Url.Should().Be("http://localhost:12000/");
            sut.ModuleType.Should().Be(Core.Business.Enums.ModuleType.Restful);
            sut.RequestModuleApi.Should().NotBeNull();
            sut.RequestModuleApi.ApiUrl.Should().Be("Service");
            sut.RequestModuleApi.MethodType.Should().Be(Core.Business.Enums.HttpMethodType.Post);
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
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).WithRequestHeaders("SOAPAction", soapActionName).BuildDefult();

            //act
            var sut = await requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            requestResponseModel.RequestType.Should().Be("Soap");
            sut.Should().NotBeNull();
            sut.ModuleEndPoints.Should().NotBeNull();
            sut.ModuleEndPoints.Should().HaveCount(1);
            sut.ModuleEndPoints[0].Id.Should().Be(1);
            sut.ModuleEndPoints[0].Url.Should().Be("http://localhost:12000/");
            sut.RequestModuleApi.Should().NotBeNull();
            sut.RequestModuleApi.SoapAction.Should().Be($"http://tempuri.org/IWCFService/myaction");
            sut.RequestModuleApi.MethodType.Should().Be(Core.Business.Enums.HttpMethodType.Post);
            sut.RequestModuleApi.RequestSoapAction.Should().Be(soapActionName);
        }

        [Fact]
        public async void when_get_module_per_api_from_cache_is_null_and_get_data_from_dbcontext_and_request_type_is_xml_content_type_and_module_end_point_is_ok()
        {
            //arrange
            string soapActionName = "myAction";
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
            var _requestResponseModelBuilder = new RequestResponseModelBuilder();

            var bodyBytes = Encoding.ASCII.GetBytes($"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ws='http://ws.sepah.com/'><soapenv:Header/><soapenv:Body><ws:{soapActionName}></ws:{soapActionName}></soapenv:Body></soapenv:Envelope>");

            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestUri(new Uri("http://localhost:12000/Module/Service"))
                .WithRequestBodyBytes(bodyBytes)
                .Build();

            var requestContext = new RequestContextBuilder(_requestResponseModelBuilder).WithRequestContentType("application/xml").BuildDefult();

            //act
            var sut = await requestManager.CheckRouting(requestResponseModel, requestContext);

            //assertion
            requestResponseModel.RequestType.Should().Be("Soap");
            sut.Should().NotBeNull();
            sut.ModuleEndPoints.Should().NotBeNull();
            sut.ModuleEndPoints.Should().HaveCount(1);
            sut.ModuleEndPoints[0].Id.Should().Be(1);
            sut.ModuleEndPoints[0].Url.Should().Be("http://localhost:12000/");
            sut.RequestModuleApi.Should().NotBeNull();
            sut.RequestModuleApi.SoapAction.Should().Be("http://tempuri.org/IWCFService/myaction");
            sut.RequestModuleApi.MethodType.Should().Be(Core.Business.Enums.HttpMethodType.Post);
            sut.RequestModuleApi.RequestSoapAction.Should().Be(soapActionName);
        }
    }
}
