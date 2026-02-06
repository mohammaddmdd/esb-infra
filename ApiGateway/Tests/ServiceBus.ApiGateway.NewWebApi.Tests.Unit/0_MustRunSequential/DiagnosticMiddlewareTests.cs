using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Models;
using FakeItEasy;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using ServiceBus.ApiGateway.NewWebApi.Tests.Unit.DiagnosticMiddlewareTest;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.MustRunSequential
{
    public class DiagnosticMiddlewareTests
    {
        #region properties & constructors
        const int Once = 1;
        private DiagnosticMiddlewareWrapper Sut;
        public DiagnosticMiddlewareTests()
        {
            var requestContext = new RequestContextBuilder().BuildRaw();
            Sut = new DiagnosticMiddlewareWrapper(requestContext, CreateAndInitiDelegate());
        }
        #endregion

        [Fact]
        public async Task If_It_Is_OriginalCall_And_requestResponseClientId_In_Not_Null_And_Log_Configged_As_Async_Then_It_Should_Add_RequestLog_Asynchronous()
        {
           SystemSettings.RequestManagerOptions.LogRequestAsync = true;

            await Sut.InvokeSut();

            A.CallTo(() => Sut.RequestManager
                              .AddRequestLogAsync(A<RequestLog>.That.IsInstanceOf(typeof(RequestLog))))
                              .MustHaveHappened(Once, Times.Exactly);
        }

        [Fact]
        public async Task If_It_Is_OriginalCall_And_requestResponseClientId_In_Not_Null_And_Log_Configged_As_Sync_Then_It_Should_Add_RequestLog_Synchronous()
        {
            SystemSettings.RequestManagerOptions.LogRequestAsync = false;

            await Sut.InvokeSut();

            A.CallTo(() => Sut.RequestManager
                              .AddRequestLogSync(A<RequestLog>.That.IsInstanceOf(typeof(RequestLog))))
                              .MustHaveHappened(Once, Times.Exactly);
        }

        [Fact]
        public async Task If_It_Is_OriginalCall_And_Caching_Is_Enabled_And_Persistance_Of_Cache_Set_As_Async_Then_It_Should_Persist_It_Asynchronous()
        {
            SystemSettings.RequestManagerOptions.EsbEnableCaching = true;
            SystemSettings.RequestManagerOptions.PersistRequestCacheAsync = true;

            await Sut.InvokeSut();

            A.CallTo(() => Sut.RequestManager
                              .AddRequestCacheAsync(A<List<RequestCache>>.That.IsInstanceOf(typeof(List<RequestCache>))))
                              .MustHaveHappened(Once, Times.Exactly);
        }

        [Fact]
        public async Task If_It_Is_OriginalCall_And_Caching_Is_Enabled_And_Persistance_Of_Cache_Set_As_Sync_Then_It_Should_Persist_It_Synchronous()
        {
            SystemSettings.RequestManagerOptions.EsbEnableCaching = true;
            SystemSettings.RequestManagerOptions.PersistRequestCacheAsync = false;

            await Sut.InvokeSut();

            A.CallTo(() => Sut.RequestManager
                              .AddRequestCacheSync(A<List<RequestCache>>.That.IsInstanceOf(typeof(List<RequestCache>))))
                              .MustHaveHappened(Once, Times.Exactly);
        }

        #region private methods
        private EsbRequestDelegate CreateAndInitiDelegate()
        {
            return new EsbRequestDelegate((innerContext) =>
            {
                var requestResponse = HelperMethods.GetRequestResponse(innerContext);
                requestResponse.Client = new ClientModel() { Id = 1 };
                requestResponse.SubscriptionApi = new SubscriptionApiModel() { Id = 1 };
                requestResponse.Module = new ModuleModel() { Id = 1 };
                requestResponse.Module.RequestModuleApi = new ModuleApiModel() { Id = 1 };
                requestResponse.OutComingHttpResponseBody = "someText";
                requestResponse.Module.RequestModuleApi.ModuleApiRegexes = new List<ModuleApiRegexSmallModel>();
                requestResponse.EsbCacheItemModel = new List<EsbCacheItemModel>
                {
                    new EsbCacheItemModel()
                    {
                        ExpireTime = new System.TimeSpan(0, 0, 2, 0),
                        CacheKey = "cachekey",
                        IsClientCache = true,
                        ModuleApiId = 1,
                        RequestBody = "body",
                        RequestId = "123456",
                        EsbCacheItem = new EsbCacheItem()
                    }
                };
                return Task.CompletedTask;
            });
        }
        #endregion

    }
}
