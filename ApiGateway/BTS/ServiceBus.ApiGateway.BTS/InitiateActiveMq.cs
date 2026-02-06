using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Interfaces;
using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.Interfaces;
using System.Collections.Generic;
using System.Collections.Concurrent;
using ServiceBus.QueueProvider.Observability;

namespace ServiceBus.ApiGateway.BTS
{
    public class InitiateActiveMq : IInitiateActiveMq
    {
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
        private readonly QueueConfiguration _queueOption;
        private readonly IMemoryCache _memoryCache;
        private readonly Options _options;
        private readonly ILogger<InitiateActiveMq> _logger;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly NodeControlManager nodeControlManager;

        private string responseQueueName;
        ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();

		public IReadOnlyCollection<string> ConsumerQueueNames => _activeMqDynamicHandler.MessageConsumers.Select(m => ((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)((Apache.NMS.ActiveMQ.MessageConsumer)m.Value).ConsumerInfo.Destination).QueueName).Distinct().ToList();

		public InitiateActiveMq(IActiveMqDynamicHandler activeMqDynamicHandler, ILogger<InitiateActiveMq> logger,
            QueueConfiguration QueueOption, IMemoryCache memoryCache, Options options, IWebHostEnvironment hostingEnvironment, 
            NodeControlManager nodeControlManager)
        {
            _activeMqDynamicHandler = activeMqDynamicHandler;
            _queueOption = QueueOption;
            _options = options;
            _memoryCache = memoryCache;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            this.nodeControlManager = nodeControlManager;

            if (_queueOption.EnableMultiWorkerProcess)
            {
                var nProcessID = Process.GetCurrentProcess().Id.ToString();
                responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;
            }
            else
                responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault();
            
        }

        public void Init()
		{
			_activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(_queueOption.SleepInBetweenRecoveryConnection);
			_activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromSeconds(_queueOption.MaxRecoveryTimeConnection);
			_activeMqDynamicHandler.MaxRetryOnExepion = _queueOption.MaxRetryOnExepion;
			//_activeMqDynamicHandler.WaitOnExceptionRecoveryTime = _queueOption.WaitOnExceptionRecoveryTime;
			_activeMqDynamicHandler.AckMode = (AcknowledgementMode)_queueOption.AcknowledgementMode;
			//todo=>  _activeMqDynamicHandler.RequestInsertWaitTime = TimeSpan.FromSeconds(_queueOption.InsertWaitTime);
			//_activeMqDynamicHandler.IsUseMemoryCache = _queueOption.IsUseMemoryCache;
			_activeMqDynamicHandler.MemoryCache = _memoryCache;

			_activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord);
			_activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Get(ActiveMqQueueName.Reversetransactions).QueueName, AcknowledgementMode.ClientAcknowledge);
			_activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.Reversetransactions).QueueName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);

			BuildAndRegisterResponseQueue();

			_activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
		}

		private void BuildAndRegisterResponseQueue()
        {
            nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, responseQueueName);

            for (int i = 0; i < _queueOption.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{responseQueueName}-{i}";
                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, (AcknowledgementMode)_queueOption.AcknowledgementMode, true);

                _activeMqDynamicHandler.CreateConsumer(responseQueueName, delegate (IMessage message)
                {
                    using var _ = message.AddConsumeMessageToTrace();

                    try
                    {
						message.Acknowledge();
                        if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                        {
                            _logger.LogInformation(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                            return;
                        }
                        nodeControlManager.IncreaseRequestCount(nodeRequestCounter, responseQueueName);
                        var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
                        _memoryCache.Remove(message.NMSCorrelationID);
                        if (asyncMessageHelper != null)//&& asyncMessageHelper.Message != null)
                        {
                            asyncMessageHelper.Message = message;
                            asyncMessageHelper.Trigger.Release();
                        }
                        nodeControlManager.DecreaseRequestCount(nodeRequestCounter, responseQueueName);
                    }
                    catch (Exception ex)
                    {
                        message.Acknowledge();
                        _logger.LogError(ex, ex.Message);
                        nodeControlManager.DecreaseRequestCount(nodeRequestCounter, responseQueueName);
                    }
                }, nameWithIndex, true);
            }
        }

        public void Release()
        {
            _activeMqDynamicHandler.ReleaseAmqObjects(new List<string> { nodeControlManager.GetNodeKey(), responseQueueName });
        }

        private T GetMemoryCache<T>(string key)
        {
            try
            {
                return _memoryCache.Get<T>(key);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
            }

            return default(T);
        }
    }
}
