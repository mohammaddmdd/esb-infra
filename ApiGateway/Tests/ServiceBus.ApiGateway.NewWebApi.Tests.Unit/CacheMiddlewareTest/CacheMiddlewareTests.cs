using FluentAssertions;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.ModelBuilders;
using System;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using FakeItEasy;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.CacheMiddlewareTest
{
    public class CacheMiddlewareTests
    {
        #region properties & constructors

        private readonly RequestResponseModelBuilder _requestResponseModelBuilder;
        private readonly ModuleApiModelBuilder _moduleApiModelBuilder;
        private readonly ModuleApiCacheItemSmalModelBuilder _moduleApiCacheItemSmalModelBuilder;
        private readonly RequestManagerOptionsBuilder _requestManagerOptionsBuilder;
        private readonly ClientModelBuilder _clientModelBuilder;
        private readonly byte[] _requestBodyByte = "{\"CustomerNumber\": \"10007\"}".ConvertToBytes();
        public CacheMiddlewareTests()
        {
            _requestResponseModelBuilder = new RequestResponseModelBuilder();
            _moduleApiModelBuilder = new ModuleApiModelBuilder();
            _requestManagerOptionsBuilder = new RequestManagerOptionsBuilder();
            _moduleApiCacheItemSmalModelBuilder = new ModuleApiCacheItemSmalModelBuilder();
            _clientModelBuilder = new ClientModelBuilder();
        }

        #endregion

        #region check state cache

        [Fact]
        public async Task If_Cache_is_Disable_In_ESB_Dashboard_And_AppSetting_Then_Cahce_Header_Should_Not_Set()
        {
            var moduleApiModel = _moduleApiModelBuilder.WithEnableCaching(false).Build();
            var requestResponseModel = _requestResponseModelBuilder.WithModuleApi(moduleApiModel).Build();
            var requestManagerOptions = _requestManagerOptionsBuilder.WithEsbEnableCaching(false).Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel, requestManagerOptions);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("FromCache");
        }

        [Fact]
        public async Task If_Cache_is_Disabled_In_ESB_Dashboard_Then_Cahce_Header_Should_Not_Set()
        {
            var moduleApiModel = _moduleApiModelBuilder.WithEnableCaching(false).Build();
            var requestResponseModel = _requestResponseModelBuilder.WithModuleApi(moduleApiModel).Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("FromCache");
        }

        [Fact]
        public async Task If_Cache_is_Disabled_In_AppSetting_Then_Cahce_Header_Should_Not_Set()
        {

            var moduleApiModel = _moduleApiModelBuilder.Build();
            var requestResponseModel = _requestResponseModelBuilder.WithModuleApi(moduleApiModel).Build();
            var requestManagerOptions = _requestManagerOptionsBuilder.WithEsbEnableCaching(false).Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel, requestManagerOptions);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("FromCache");
        }

        [Fact]
        public async Task If_Cache_is_Disabled_Then_EsbDelegate_Should_Called()
        {
            var moduleApiModel = _moduleApiModelBuilder.Build();
            var requestResponseModel = _requestResponseModelBuilder.WithModuleApi(moduleApiModel).Build();
            var requestManagerOptions = _requestManagerOptionsBuilder.WithEsbEnableCaching(false).Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel, requestManagerOptions);
            sut.Delegate = A.Fake<EsbRequestDelegate>();

            await sut.Invoke();

            A.CallTo(() => sut.Delegate(A<RequestContext>.Ignored)).MustHaveHappened(1, Times.Exactly);
        }
        #endregion

        #region data from esb

        //todo: ask
        [Fact]
        public async Task If_Cache_is_Enable_And_First_Request_For_Uniqe_Key_Then_Caching_Set_From_Data_ESB_And_Response_From_Mediator()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithCacheValidResponse("\"rsCode\":0").WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder.WithModuleApi(moduleApiModel).Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());

            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("false");
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Header_Request_Is_OnlyCache_Then_Caching_Set_Data_From_ESB_And_Get_Response_From_Redis_Or_DataBase()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
               .WithRequestBodyBytes(_requestBodyByte)
               .WithRequestHeader("UseCache", new string[] { "2" })
               .WithModuleApi(moduleApiModel)
               .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();
            
            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("true");
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("CacheDateTime");
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Header_Request_Is_WithCache_Then_Caching_Set_Data_From_ESB_And_Get_Response_From_Mediator()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder
                .WithCacheId(Guid.NewGuid().ToString())
                .WithModuleApiCacheItem(moduleApiCacheItem)
                .Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestHeader("UseCache", new string[] { "1" })
                .WithModuleApi(moduleApiModel)
                .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("false");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("CacheDateTime");
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Request_OnlyCache_Then_Check_CacheKey_With_Esb_Response_Is_Null_And_NotFound()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithCacheId(Guid.NewGuid().ToString()).WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
              .WithRequestBodyBytes(_requestBodyByte)
              .WithRequestHeader("UseCache", new string[] { "2" })
              .WithModuleApi(moduleApiModel)
              .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Content.Should().Contain("\"IsSuccess\":false");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("CacheDateTime");

        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Request_WithOutCache_Then_Caching_Set_From_Data_ESB_And_Response_From_Mediator()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithCacheValidResponse("\"rsCode\":0").WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestBodyBytes(_requestBodyByte)
                .WithRequestHeader("UseCache", new string[] { "0" })
                .WithModuleApi(moduleApiModel)
                .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());

            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("false");
            requestResponse.EsbCacheItemModel.Should().HaveCountGreaterThan(0);
        }

        #endregion

        #region date from client

        [Fact]
        public async Task If_Cache_is_Enable_And_First_Request_For_Uniqe_Key_Then_Caching_Set_From_Data_Client_And_Response_From_Mediator()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestBodyBytes(_requestBodyByte)
                .WithClient(_clientModelBuilder.Build())
                .WithRequestHeader("UseCache", new string[] { "1" })
                .WithRequestHeader("CacheKey", new string[] { Guid.NewGuid().ToString() })
                .WithRequestHeader("ExpireTime", new string[] { "1H" })
                .WithRequestHeader("AcceptResponse", new string[] { "(\"IsSuccess\":true && \"RsCode\":0)|| httpstatuscode = 200 " })
                .WithModuleApi(moduleApiModel)
                .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("false");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("CacheDateTime");
            requestResponse.EsbCacheItemModel.Should().HaveCountGreaterThan(1);
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Header_Request_Is_OnlyCache_Then_Caching_Set_Data_From_Client_And_Get_Response_From_Redis_Or_DataBase()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestBodyBytes(_requestBodyByte)
                .WithClient(_clientModelBuilder.Build())
                .WithRequestHeader("UseCache", new string[] { "2" })
                .WithRequestHeader("CacheKey", new string[] { "Test1992" })
                .WithRequestHeader("ExpireTime", new string[] { "1H" })
                .WithRequestHeader("AcceptResponse", new string[] { "(\"IsSuccess\":true && \"RsCode\":0)|| httpstatuscode = 200 " })
                .WithModuleApi(moduleApiModel)
                .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("true");
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("CacheDateTime");
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Header_Request_Is_WithCache_Then_Caching_Set_Data_From_Client_And_Get_Response_From_Mediator()
        {
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestBodyBytes(_requestBodyByte)
                .WithClient(_clientModelBuilder.Build())
                .WithRequestHeader("UseCache", new string[] { "1" })
                .WithRequestHeader("CacheKey", new string[] { Guid.NewGuid().ToString() })
                .WithRequestHeader("ExpireTime", new string[] { "1H" })
                .WithRequestHeader("AcceptResponse", new string[] { "(\"IsSuccess\":true && \"RsCode\":0)|| httpstatuscode = 200 " })
                .WithModuleApi(moduleApiModel)
                .Build();
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("false");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("CacheDateTime");
            requestResponse.EsbCacheItemModel.Should().HaveCountGreaterThan(0);
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Request_OnlyCache_Then_Check_CacheKey_With_Client_Response_Is_Null_And_NotFound()
        {
             
            var moduleApiCacheItem = _moduleApiCacheItemSmalModelBuilder.Build();
            var moduleApiModel = _moduleApiModelBuilder.WithModuleApiCacheItem(moduleApiCacheItem).Build();
            var requestResponseModel = _requestResponseModelBuilder
                     .WithRequestBodyBytes(_requestBodyByte)
                     .WithClient(_clientModelBuilder.Build())
                     .WithRequestHeader("UseCache", new string[] { "2" })
                     .WithRequestHeader("CacheKey", new string[] { "Test1993" })
                     .WithRequestHeader("ExpireTime", new string[] { "1H" })
                     .WithRequestHeader("AcceptResponse", new string[] { "(\"IsSuccess\":true && \"RsCode\":0)|| httpstatuscode = 200 " })
                     .WithModuleApi(moduleApiModel)
                     .Build();

            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Content.Should().Contain("\"IsSuccess\":false");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("CacheDateTime");

        }

        #endregion

        #region date from client & ESB Is Null

        [Fact]
        public async Task If_Cache_is_Enable_And_Data_In_ESB_And_Client_Is_Null_Then_Cache_Header_Should_Set_As_False()
        {
            var moduleApiModel = _moduleApiModelBuilder.Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestBodyBytes(_requestBodyByte)
                .WithModuleApi(moduleApiModel)
                .Build(); ;
            var sut = new CacheMiddlewareWrapper(requestResponseModel);

            await sut.Invoke();

            var requestResponse = HelperMethods.GetRequestResponse(sut.GetRequestContext());
            requestResponse.EsbResponseMessage.Should().NotBeNull();
            requestResponse.EsbResponseMessage.Headers.Should().ContainKey("FromCache");
            requestResponse.EsbResponseMessage.Headers["FromCache"].Should().BeEquivalentTo("false");
            requestResponse.EsbResponseMessage.Headers.Should().NotContainKey("CacheDateTime");
        }

        [Fact]
        public async Task If_Cache_is_Enable_And_Data_In_ESB_And_Client_Is_Null_Then_EsbRequestDelegate_Should_Be_Called()
        {
            var moduleApiModel = _moduleApiModelBuilder.Build();
            var requestResponseModel = _requestResponseModelBuilder
                .WithRequestBodyBytes(_requestBodyByte)
                .WithModuleApi(moduleApiModel)
                .Build(); ;
            var sut = new CacheMiddlewareWrapper(requestResponseModel);
            sut.Delegate = A.Fake<EsbRequestDelegate>();

            await sut.Invoke();

            A.CallTo(() => sut.Delegate(A<RequestContext>.Ignored)).MustHaveHappened(1, Times.Exactly);
        }

        #endregion

    }
}
