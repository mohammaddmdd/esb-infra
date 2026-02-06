using Confluent.Kafka;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Infra.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Header = ServiceBus.ApiGateway.Core.Infra.MessageQueue.Header;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.NewWebApi.MediatorWatcher;

namespace ServiceBus.ApiGateway.NewWebApi.Handler.EventBus
{

    public class EventListener : IEventListener
    {
        private readonly ModuleApi _moduleApi;
        private readonly string _topicName;
        private readonly IEventProcessor _eventProcessor;
        private readonly string _groupId;
        private readonly Mediator _wrapperMediator;
        private readonly AcknowledgementStrategy _acknowledgementStrategy;
        private readonly ProcessStrategy _proceessStrategy;
        private List<ConsumeResult<Null, string>> _consumedMessages;
        private readonly TimeSpan _elapsedMiliSec;
        private readonly int _batchcount;
        private readonly bool _isBatch;
        private readonly NodeControlManager nodeControlManager;
        private Stopwatch _watcher;
        Stack<bool> nodeRequestCounter = new Stack<bool>();

        public EventListener(EventListenerInitiateModel initiateModel, NodeControlManager nodeControlManager)
        {

            _moduleApi = initiateModel.ModuleApi;
            _topicName = initiateModel.TopicName;
            _eventProcessor = initiateModel.EventProcessor;
            _groupId = initiateModel.GroupId;
            _wrapperMediator = initiateModel.WrapperMediator;
            _acknowledgementStrategy = initiateModel.AcknowledgementStrategy;
            _proceessStrategy = initiateModel.ProcessStrategy;
            _elapsedMiliSec = initiateModel.ElapsedBatchTime;
            _batchcount = initiateModel.BatchCount;
            _isBatch = initiateModel.IsBatch;
            if (_isBatch)
            {
                _consumedMessages = new List<ConsumeResult<Null, string>>();
            }

            this.nodeControlManager = nodeControlManager;
        }
        public async Task EventBusMessageListener(ConsumeResult<Null, string> result, IConsumer<Null, string> consumer)
        {
            try
            {
                if (nodeControlManager.IsProcessingLocked())
                {
                    StaticLogger.Logger.Debug($"Node incomming Kafka request is locked");
                }
                else
                {
                    if (_isBatch)
                    {

                        if (!_consumedMessages.Any() || _consumedMessages.Count == 0)
                            _watcher = Stopwatch.StartNew();
                        else
                            _watcher.Start();

                        if (_watcher.Elapsed < _elapsedMiliSec && _consumedMessages.Count < _batchcount)
                            _consumedMessages.Add(result);
                        else
                        {
                            _consumedMessages.Add(result);
                            _watcher.Reset();
                            consumer.Commit();

                            var route = "/" + _moduleApi.Module.ModuleSection + (_moduleApi.ApiUrl.StartsWith("/") ? _moduleApi.ApiUrl : "/" + _moduleApi.ApiUrl);

                            var body = new List<JObject>();
                            var headers = new Dictionary<string, string>();
                            foreach (var item in _consumedMessages)
                            {
                                var singleMessage = item.Message.Value.JsonDeserialize<KafkaMessageModel>();
                                body.Add(JObject.Parse(singleMessage.Content.ToString()));
                                foreach (var header in singleMessage.Headers)
                                {
                                    headers.Add(header.Key, header.Value);
                                }
                            }

                            var message = new KafkaMessageModel()
                            {
                                Content = body.ToString(),
                                Headers = headers,
                                GroupId = _groupId,
                                Route = route,
                                //DateTime =,
                                //EventUid =,
                                //ProducerCode =,
                                //Response =,
                                //Version =,
                            };
                            _consumedMessages.Clear();
                            nodeControlManager.IncreaseRequestCount(EventBusManagerService.nodeRequestCounter, "Kafka");
                            if (_proceessStrategy == ProcessStrategy.sync)
                                await _eventProcessor.ProccessMessage(message, _wrapperMediator?.NameSpace);
                            else
                                _eventProcessor.ProccessMessage(message, _wrapperMediator?.NameSpace);
                            nodeControlManager.DecreaseRequestCount(EventBusManagerService.nodeRequestCounter, "Kafka");
                        }
                    }
                    else
                    {

                        if (_acknowledgementStrategy == AcknowledgementStrategy.Before)
                            consumer.Commit();

                        var route = "/" + _moduleApi.Module.ModuleSection + (_moduleApi.ApiUrl.StartsWith("/") ? _moduleApi.ApiUrl : "/" + _moduleApi.ApiUrl);

                        var message = result.Message.Value.JsonDeserialize<KafkaMessageModel>();
                        message.GroupId = _groupId;
                        message.Route = route;

                        nodeControlManager.IncreaseRequestCount(EventBusManagerService.nodeRequestCounter, "Kafka");
                        if (_proceessStrategy == ProcessStrategy.sync)
                            await _eventProcessor.ProccessMessage(message, _wrapperMediator?.NameSpace);
                        else
                            _eventProcessor.ProccessMessage(message, _wrapperMediator?.NameSpace);

                        nodeControlManager.DecreaseRequestCount(EventBusManagerService.nodeRequestCounter, "Kafka");
                        if (_acknowledgementStrategy == AcknowledgementStrategy.After)
                            consumer.Commit();
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }

    public class EventListenerInitiateModel
    {
        public ModuleApi ModuleApi { get; set; }
        public string TopicName { get; set; }
        public IEventProcessor EventProcessor { get; set; }
        public string GroupId { get; set; }
        public Mediator WrapperMediator { get; set; }
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
        public ProcessStrategy ProcessStrategy { get; set; }
        public int BatchCount { get; set; }
        public TimeSpan ElapsedBatchTime { get; set; }
        public bool IsBatch { get; set; }
    }
}
