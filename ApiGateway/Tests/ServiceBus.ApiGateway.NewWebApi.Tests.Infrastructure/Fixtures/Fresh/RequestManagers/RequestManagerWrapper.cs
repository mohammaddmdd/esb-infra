using AutoMapper;
using FakeItEasy;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.FTP.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.QueueProvider.Interfaces;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class RequestManagerWrapper : RequestManager
    {
        public RequestManagerWrapper(
            BaseContext context,
            ISubscriptionThrottleService subscriptionThrottleService,
            IBackendCacheService cacheService,
            IClientKeyStore clientKeyStore,
            ILogger<RequestManager> logger,
            LogOptions logOptions,
            IMapper mapper,
            IHarimCryptographyService cryptographyService,
            QueueConfiguration queueConfig,
            IHttpClientFactory httpClientFactory,
            IRequestCacheService requestCacheService,
            CustomConfigurationRoot configuration,
            IActiveMqDynamicHandler dynamicHandler,
            IEventBusHandler eventBusHandler,
            IMediatorHandler mediatorHandler)
            : base(context, subscriptionThrottleService, cacheService,
                  clientKeyStore, logger, logOptions, mapper, cryptographyService,
                  queueConfig, httpClientFactory, requestCacheService, configuration, dynamicHandler, 
                  eventBusHandler, mediatorHandler, A.Fake<IFtpWebRequestFactory>(), 
                  A.Fake<FtpConnectionOptions>(), A.Fake<IMemoryCache>(), new ApiInputTypeDictionary()) { }

        public ModuleModel ModuleModel { get; set; }
        public Client Client { get; set; }

        protected override Task<ModuleModel> GetModuleAsync(string moduleSection)
        {
            return Task.FromResult(ModuleModel);
        }

        protected override Task<Client> GetClientByIpFromDb(string ipAddress)
        {
            return Task.FromResult(Client);
        }
    }
}

