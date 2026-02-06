using Apache.NMS;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ServiceBus.ApiGateway.NewWebApi.Handler
{
    public class InitiateActiveMq : IInitiateActiveMq
    {
        private readonly ILogger<InitiateActiveMq> _logger;
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly QueueConfiguration _queueOption;
        private readonly DispatcherOptions _dispatcherOptions;
        private readonly IMemoryCache _memoryCache;
        private readonly QueueRequestOption _queueRequestOption;
        private readonly NodeControlManager nodeControlManager;
		private string responseQueueName;
        ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();

		public IReadOnlyCollection<string> ConsumerQueueNames => _activeMqDynamicHandler.MessageConsumers.Select(m => ((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)((Apache.NMS.ActiveMQ.MessageConsumer)m.Value).ConsumerInfo.Destination).QueueName).Distinct().ToList();

		public InitiateActiveMq(ILogger<InitiateActiveMq> logger,
                                IActiveMqDynamicHandler activeMqDynamicHandler,
                                IWebHostEnvironment hostingEnvironment,
                                QueueConfiguration QueueOption,
                                DispatcherOptions dispatcherOptions,
                                IMemoryCache memoryCache,
                                QueueRequestOption queueRequestOption,
                                NodeControlManager nodeControlManager)//, IActiveMqHandlerContainer handlerContainer
        {
            _queueRequestOption = queueRequestOption;
            this.nodeControlManager = nodeControlManager;
			_logger = logger;
            _activeMqDynamicHandler = activeMqDynamicHandler;
            _hostingEnvironment = hostingEnvironment;
            _queueOption = QueueOption;
            _dispatcherOptions = dispatcherOptions;
            _memoryCache = memoryCache;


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
            if (!SystemSettings.RequestManagerOptions.EnableAmq)
                return; 

            _activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(_queueOption.SleepInBetweenRecoveryConnection);
            _activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromMilliseconds(_queueOption.MaxRecoveryTimeConnection);
            _activeMqDynamicHandler.MaxRetryOnExepion = _queueOption.MaxRetryOnExepion;

            _activeMqDynamicHandler.AckMode = (AcknowledgementMode)_queueOption.AcknowledgementMode;
            _activeMqDynamicHandler.MemoryCache = _memoryCache;

            _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord);

            var zone = QueueExecutorZoneManager.Deserialize(_dispatcherOptions.CurrentZone);
            zone.QueueName = zone.QueueName.AppendAppVersion();
            _activeMqDynamicHandler.CreateSession(zone.QueueName, (AcknowledgementMode)_queueOption.AcknowledgementMode);
            _activeMqDynamicHandler.CreateDestination(zone.QueueName);
            _activeMqDynamicHandler.CreateProducer(zone.QueueName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);


            var queueName = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
            if (!string.IsNullOrEmpty(queueName))
            {
                queueName = queueName.Insert(queueName.IndexOf('?'), $"/{Environment.MachineName}");
                _activeMqDynamicHandler.CreateSession(queueName, (AcknowledgementMode)_queueOption.AcknowledgementMode);
                _activeMqDynamicHandler.CreateDestination(queueName);
                _activeMqDynamicHandler.CreateProducer(queueName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);

            }
            else
                _logger.LogError("AsyncRequestListenQueueName is EmptyOrNull CheckSettings!");



            _activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions).QueueName, (AcknowledgementMode)_queueOption.AcknowledgementMode);
            _activeMqDynamicHandler.CreateDestination(QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions).QueueName);
            _activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions).QueueName, MsgDeliveryMode.Persistent, _queueOption.EnableProducerHealthCheck);

            _activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Get(ActiveMqQueueName.TransactionsSync).QueueName, (AcknowledgementMode)_queueOption.AcknowledgementMode);
            _activeMqDynamicHandler.CreateDestination(QueueExecutorZoneManager.Get(ActiveMqQueueName.TransactionsSync).QueueName);
            _activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.TransactionsSync).QueueName, MsgDeliveryMode.Persistent, _queueOption.EnableProducerHealthCheck);


            _activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Get(ActiveMqQueueName.EndpointLogs).QueueName, (AcknowledgementMode)_queueOption.AcknowledgementMode);
            _activeMqDynamicHandler.CreateDestination(QueueExecutorZoneManager.Get(ActiveMqQueueName.EndpointLogs).QueueName);
            _activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.EndpointLogs).QueueName, MsgDeliveryMode.Persistent, _queueOption.EnableProducerHealthCheck);

            _activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseInProgress).QueueName, (AcknowledgementMode)_queueOption.AcknowledgementMode);
            _activeMqDynamicHandler.CreateDestination(QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseInProgress).QueueName);
            _activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseInProgress).QueueName, MsgDeliveryMode.Persistent, _queueOption.EnableProducerHealthCheck);

            nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, responseQueueName);

            for (int i = 0; i < _queueOption.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{responseQueueName}-{i}";

                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, (AcknowledgementMode)_queueOption.AcknowledgementMode, true);

                _activeMqDynamicHandler.CreateConsumer(responseQueueName, delegate (IMessage message)
                    {
						try
                        {
							message.Acknowledge();
                            if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                            {
                                _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                                return;
                            }
                            nodeControlManager.IncreaseRequestCount(nodeRequestCounter, responseQueueName);

                            var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
                            if (asyncMessageHelper != null)
                            {
                                _memoryCache.Remove(message.NMSCorrelationID);
                                asyncMessageHelper.Message = message;
                                asyncMessageHelper.Trigger.Release();
                            }
                            else
                                _logger.LogInformation($"NoMessage Found with CId: {message.NMSCorrelationID} - Message: {message}");
                            nodeControlManager.DecreaseRequestCount(nodeRequestCounter, responseQueueName);
                        }
                        catch (Exception ex)
                        {
							_logger.LogError(ex, $"Exception occured:");
                            throw;
                        }
                    }, nameWithIndex, true);

                if (!_queueRequestOption.EnableQueueRequest && _queueOption.EnableDlqConsumer)
                    DlqConsumer.Create(_activeMqDynamicHandler, _logger);

                _activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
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
