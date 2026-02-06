using AutoMapper;
using FakeItEasy;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class RequestManagerBuilder
    {
        private IRequestCacheService _requestCacheService = A.Fake<IRequestCacheService>();
        private ILogger<RequestManager> _logger = A.Fake<ILogger<RequestManager>>();
        private  LogOptions _logOptions = A.Fake<LogOptions>();
        private IEventBusHandler _eventBusHandler = A.Fake<IEventBusHandler>();
        private IMediatorHandler _mediatorHandler = A.Fake<IMediatorHandler>();
         
        private BaseContext _baseContext = A.Fake<BaseContext>();
        private IBackendCacheService _backendCacheService = A.Fake<IBackendCacheService>();
        private IClientKeyStore _clientKeyStore = A.Fake<IClientKeyStore>();
        private IMapper _mapper = A.Fake<IMapper>();
        private ModuleModel _moduleModel;
        private Client _client;


        public RequestManagerBuilder WithIMapper(IMapper mapper)
        {
            _mapper = mapper;
            return this;
        }
        
        public RequestManagerBuilder WithClientKeyStore(IClientKeyStore clientKeyStore)
        {
            _clientKeyStore = clientKeyStore;
            return this;
        }
        
        public RequestManagerBuilder WithBaseContext(BaseContext baseContext) 
        {
            _baseContext = baseContext;
            return this;
        }
        
        public RequestManagerBuilder WithBackendCacheService(IBackendCacheService backendCacheService) 
        {
            _backendCacheService = backendCacheService;
            return this;
        }

        public RequestManagerBuilder WithClientFromDataBase(Client client)
        {
            _client = client;
            return this;
        }

        public RequestManagerBuilder WithModuleModel(ModuleModel moduleModel)
        {
            _moduleModel = moduleModel;
            return this;
        }

        public IRequestManager Build()
        {
            var moqRequestManager = new RequestManagerWrapper(_baseContext, null, _backendCacheService,
                _clientKeyStore, _logger, _logOptions, _mapper, null, null,
               null, _requestCacheService, null, null, _eventBusHandler, _mediatorHandler);

            moqRequestManager.ModuleModel = _moduleModel;
            moqRequestManager.Client = _client;

            return moqRequestManager;
        }
    }
    }

