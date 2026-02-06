using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Models
{
    public class EventBusManagerContainer
    {
        public EventBusManagerContainer()
        {
            EventBusManagers = new List<EventBusManager>();

        }
        public List<EventBusManager> EventBusManagers { get; set; }

        public IEventBusHandler<string> CreateHandler(string serverName, string topicName, EventBusOptions eventBusOptions ,SchemaRegistryOptions schemaRegistryOptions , ZipkinOptions zipkinOptions , ILogger<KafkaHandler<string>> logger)
        {
            var manager = new EventBusManager()
            {
                ServerName = serverName,
                TopicName = topicName,
                EventBusHandler = new KafkaHandler<string>(eventBusOptions,zipkinOptions,schemaRegistryOptions, logger)
            };

            return manager.EventBusHandler;
        }
        public EventBusManager GetManager(string topicId)
        {
            return EventBusManagers.FirstOrDefault(e => e.TopicId == topicId);
        }

        public async Task AddConsumer(AddEventConsumerCommandModel commandModel)
        {
            var manager = EventBusManagers.FirstOrDefault(e => e.EventBusHandler == commandModel.EventBusHandler);
            if (manager == null)
            {
                manager = new EventBusManager();
                manager.TopicName = commandModel.TopicName;
                manager.TopicId = commandModel.TopicId;
                manager.ServerName = commandModel.ServerAddress;
                manager.EventBusHandler = commandModel.EventBusHandler;
                manager.AckStrategies.TryAdd(commandModel.GrroupId, commandModel.AcknowledgementStrategy);
                manager.Username = commandModel.Username;
                manager.Password = commandModel.Password;
                EventBusManagers.Add(manager);

            }
            manager.GroupIds.TryAdd(commandModel.EventModuleApiId,commandModel.GrroupId);
            await commandModel.EventBusHandler.CreateConsumer(manager.ServerName, manager.TopicName, commandModel.GrroupId, commandModel.Username,
                                    commandModel.Password, commandModel.EventListener.EventBusMessageListener,commandModel.ClientId,commandModel.UseSchemaRegistry);
            manager.IsActive.Add(commandModel.EventModuleApiId);
            manager.AckStrategies.TryAdd(commandModel.GrroupId, commandModel.AcknowledgementStrategy);

            manager.ProcessStrategies.TryAdd(commandModel.GrroupId, commandModel.ProcessStrategy);
            manager.BatchCounts.TryAdd(commandModel.GrroupId, commandModel.BatchCount);
            manager.IsBatches.TryAdd(commandModel.GrroupId, commandModel.IsBatch);
            manager.BatchTimes.TryAdd(commandModel.GrroupId, commandModel.BatchTime);

        }

        public async Task TopicChanged(string topicId, string newTopicName, string username, string password, List<IEventListener> messageListeners,string clientId , bool useSchemaRegistry)
        {
            var manager = EventBusManagers.FirstOrDefault(e => e.TopicId == topicId);
            if (manager != null)
            {
                manager.TopicName = newTopicName;
                manager.Username = username;
                manager.Password = password;
                foreach (var item in manager.GroupIds)
                {
                    manager.EventBusHandler.RemoveConsumer(item.Value);
                    foreach (var listener in messageListeners)
                    {
                       await manager.EventBusHandler.CreateConsumer(manager.ServerName, manager.TopicName, item.Value, username, password, listener.EventBusMessageListener,clientId,useSchemaRegistry);
                    }
                }
            }

        }
        public void ServerChanged(string topicId, string newServerAddress, string username, string password, List<IEventListener> messageListeners, string clientId, bool useSchemaRegistry = true)
        {
            var manager = EventBusManagers.FirstOrDefault(e => e.TopicId == topicId);
            if (manager != null)
            {
                manager.ServerName = newServerAddress;
                manager.Username = username;
                manager.Password = password;

                foreach (var item in manager.GroupIds)
                {
                    manager.EventBusHandler.RemoveConsumer(item.Value);
                    foreach (var listener in messageListeners)
                    {
                        manager.EventBusHandler.CreateConsumer(manager.ServerName, manager.TopicName, item.Value, username, password, listener.EventBusMessageListener, clientId, useSchemaRegistry);
                    }

                }
            }
        }

        public void RemoveManager(string TopicId)
        {
            var manager = EventBusManagers.First(e => e.TopicId == TopicId);
            foreach (var item in manager.GroupIds)
            {
                manager.EventBusHandler.RemoveConsumer(item.Value);
            }
            EventBusManagers.Remove(manager);
        }


    }
}
