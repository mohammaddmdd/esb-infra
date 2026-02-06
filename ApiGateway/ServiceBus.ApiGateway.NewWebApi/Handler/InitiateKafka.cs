using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.NewWebApi.Handler.EventBus;
using ServiceBus.QueueProvider;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Handler
{
    public class InitiateKafka
    {
        private readonly ILogger<InitiateKafka> _logger;
        public static BaseContext _context;
        private readonly IEventProcessor _eventProcessor;
        private readonly EventBusManagerContainer _eventBusManagerContainer;
        private readonly EventBusOptions _eventBusOptions;
        private readonly SchemaRegistryOptions _schemaRegistry;
        private readonly ZipkinOptions _zipkin;
        private readonly ILoggerFactory _loggerFactory;
        private readonly NodeControlManager nodeControlManager;

        public InitiateKafka(ILogger<InitiateKafka> logger,
                             IEventProcessor eventProcessor,
                             EventBusManagerContainer eventBusManagerContainer,
                             EventBusOptions eventBusOptions,
                             SchemaRegistryOptions schemaRegistryOptions,
                             ZipkinOptions  zipkinOptions,
                             ILoggerFactory loggerFactory,
                             NodeControlManager nodeControlManager)
        {
            _logger = logger;

            _eventProcessor = eventProcessor;
            _eventBusManagerContainer = eventBusManagerContainer;
            _eventBusOptions = eventBusOptions;
            _loggerFactory = loggerFactory;
            this.nodeControlManager = nodeControlManager;
            _schemaRegistry = schemaRegistryOptions; 
            _zipkin= zipkinOptions;
            _eventProcessor.Init();
        }
        public async Task Init(BaseContext context)
        {

            try
            {
                _context = context;
                var topics = _context.EventBusTopics
               .Include(i => i.EventBusTopicModuleApis)
               .Include("EventBusTopicModuleApis.ModuleApi")
               .Include("EventBusTopicModuleApis.ModuleApi.Module")
               .Include("EventBusTopicModuleApis.WrapperMediator")
               .ToList();

                foreach (var item in topics)
                {
                    var handler = _eventBusManagerContainer.CreateHandler(item.Address, item.Name, _eventBusOptions,_schemaRegistry,_zipkin, _loggerFactory.CreateLogger<KafkaHandler<string>>());
                    foreach (var eventBusTopicModuleApi in item.EventBusTopicModuleApis)
                    {
                        if (eventBusTopicModuleApi.IsActive)
                        {
                            var listnerInitModel = new EventListenerInitiateModel()
                            {
                                ModuleApi = eventBusTopicModuleApi.ModuleApi,
                                TopicName = item.Name,
                                EventProcessor = _eventProcessor,
                                GroupId = eventBusTopicModuleApi.GroupId,
                                WrapperMediator = eventBusTopicModuleApi.WrapperMediator,
                                AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                IsBatch = eventBusTopicModuleApi.IsBatch,
                                ElapsedBatchTime = TimeSpan.FromMilliseconds(eventBusTopicModuleApi.MaxBatchTime),
                                ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,


                            };
                            var listener = new EventListener(listnerInitModel, nodeControlManager);

                            var commandModel = new AddEventConsumerCommandModel()
                            {
                                AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy, 
                                BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                BatchTime = eventBusTopicModuleApi.MaxBatchTime,
                                EventBusHandler = handler,
                                EventListener = listener,
                                GrroupId = eventBusTopicModuleApi.GroupId,
                                IsBatch = eventBusTopicModuleApi.IsBatch,
                                ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,
                                ServerAddress = item.Address,
                                TopicId = item.Id.ToString(),
                                TopicName = item.Name,
                                Username = item.UserName,
                                Password = item.Password,
                                EventModuleApiId = eventBusTopicModuleApi.Id.ToString(),
                                ClientId = item.ClientId, 
                                UseSchemaRegistry = item.UseSchemaRegistry, 

                            };

                            await _eventBusManagerContainer.AddConsumer(commandModel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ExcInIntiateEventBus");
                throw ex;
            }
        }
    }
}
