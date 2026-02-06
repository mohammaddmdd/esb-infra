using Apache.NMS;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Observability;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace ProxyApi.Workers
{
	public class ActiveMqInitializer : IInitiateActiveMq
	{
		private readonly ILogger<ActiveMqInitializer> _logger;
		private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
		private readonly IMemoryCache _memoryCache;
		private readonly NodeControlManager nodeControlManager;
		private readonly QueueConfiguration _queueOption;
		private readonly IWebHostEnvironment _hostingEnvironment;
		private string responseQueueName;
		ConcurrentStack<bool> counter = new ConcurrentStack<bool>();

		public IReadOnlyCollection<string> ConsumerQueueNames => _activeMqDynamicHandler.MessageConsumers.Select(m => ((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)((Apache.NMS.ActiveMQ.MessageConsumer)m.Value).ConsumerInfo.Destination).QueueName).Distinct().ToList();

		public ActiveMqInitializer(ILogger<ActiveMqInitializer> logger,
								   IActiveMqDynamicHandler activeMqDynamicHandler,
								   QueueConfiguration QueueOption,
								   IMemoryCache memoryCache,
								   IWebHostEnvironment hostingEnvironment,
								   NodeControlManager nodeControlManager)
		{
			this._logger = logger;
			this._activeMqDynamicHandler = activeMqDynamicHandler;
			this._memoryCache = memoryCache;
			this.nodeControlManager = nodeControlManager;
			_queueOption = QueueOption;
			_hostingEnvironment = hostingEnvironment;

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
			_activeMqDynamicHandler.AckMode = (AcknowledgementMode)_queueOption.AcknowledgementMode;
			_activeMqDynamicHandler.MemoryCache = _memoryCache;

			//  _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord);

			nodeControlManager.RegisterCounter(counter, RequestType.Queue, responseQueueName);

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
								_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
								return;
							}
							nodeControlManager.IncreaseRequestCount(counter, responseQueueName);
							var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
							if (asyncMessageHelper != null)
							{
								_memoryCache.Remove(message.NMSCorrelationID);
								asyncMessageHelper.Message = message;
								asyncMessageHelper.Trigger.Release();
							}
							else
								_logger.LogInformation($"NoMessage Found with CId: {message.NMSCorrelationID} - Message: {message}");
							//nodeControlManager.DecreaseRequestCount(responseQueueName);
							nodeControlManager.DecreaseRequestCount(counter, responseQueueName);

						}
						catch (Exception ex)
						{
							_logger.LogError(ex, $"Exception occured:");
							throw;
						}
					}, nameWithIndex, true);
			}

			_activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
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

		public void Release()
		{
			_activeMqDynamicHandler.ReleaseAmqObjects(new List<string> { nodeControlManager.GetNodeKey(), responseQueueName });
		}
	}
}
