using Apache.NMS;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Http;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Observability;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.HostedServices
{
	public class GetAllQueuesHostedService : IHostedService
	{
		public static List<string> HardCodedQueueList { get; set; } = new();
		private ConcurrentDictionary<string, string> queueLists { get; set; } = new ConcurrentDictionary<string, string>();
		private readonly ILogger<GetAllQueuesHostedService> _logger;
		private Timer? _timer = null;
		private readonly QueueConfiguration _option;
		private readonly IHttpRequestHandler _httpRequestHandler;
		private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
		private readonly RRMConfiguration _rrmConfiguration;
		private readonly IGeneralListenerContainer _generalListenerContainer;
		private readonly NodeControlManager nodeControlManager;
		Dictionary<string, ConcurrentStack<bool>> nodeRequestCounterQueues = new Dictionary<string, ConcurrentStack<bool>>();
		private readonly IncomingQFilter _incomingQFilter;

		public GetAllQueuesHostedService(ILogger<GetAllQueuesHostedService> logger,
			QueueConfiguration option,
			IHttpRequestHandler httpRequestHandler,
			IActiveMqDynamicHandler activeMqDynamicHandler,
			RRMConfiguration rrmConfiguration,
			IGeneralListenerContainer generalListenerContainer,
			NodeControlManager nodeControlManager,
			IncomingQFilter incomingQFilter)
		{
			_logger = logger;
			_option = option;
			_httpRequestHandler = httpRequestHandler;
			_activeMqDynamicHandler = activeMqDynamicHandler;
			_rrmConfiguration = rrmConfiguration;
			_generalListenerContainer = generalListenerContainer;
			this.nodeControlManager = nodeControlManager;
			_incomingQFilter = incomingQFilter;
		}

		public Task StartAsync(CancellationToken cancellationToken)
		{
			try
			{
				_logger.LogInformation("CheckActiveMqHostedService running.");

				DoWork(null);

				if (_option.JobEnable)
				{
					_logger.LogInformation("CheckActiveMqHostedService is working.");
					_timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(_option.JobPeriod));
				}
				else
					_logger.LogInformation("CheckActiveMqHostedService is disable.");

				return Task.CompletedTask;
			}
			catch (Exception ex)
			{
				_timer?.Change(Timeout.Infinite, 0);
				_logger.LogError(ex, $"CheckActiveMqHostedService. Error: {ex.Message}.");
				return Task.CompletedTask;
			}
		}
		private void DoWork(object? state)
		{
			try
			{
				if (nodeControlManager.IsProcessingLocked())
				{
					_logger.LogInformation($"GetAllQueuesHostedService - DoWork. Locked");
					return;
				}

				SetStackCounters();
				HardCodedQueueList.ForEach(queuename => CreateProducerAndConsumer(queuename, _option.ConcurrentConsumers));

				var qNames = GetQueueNames();
				var relatedQueues = qNames.Where(a => a.StartsWith(_rrmConfiguration.CurrentZone, StringComparison.OrdinalIgnoreCase) && a.EndsWith(QueueExecutorZoneManager.AppVersion(), StringComparison.OrdinalIgnoreCase)).ToList();
				foreach (var queueName in relatedQueues)
				{
					var queuIncomingQFilter = _incomingQFilter.Queues?.Values.FirstOrDefault(a => a.QName == queueName);
					var concurrentConsumers = queuIncomingQFilter?.ConcurrentConsumers ?? _option.ConcurrentConsumers;
					CreateProducerAndConsumer(queueName, concurrentConsumers);
				}

				CreateProducerAndConsumer(_rrmConfiguration.CurrentZone.AppendAppVersion(), _option.ConcurrentConsumers);
			}
			catch (Exception ex)
			{
				_timer?.Change(Timeout.Infinite, 0);
				_logger.LogError(ex, $"CheckActiveMqHostedService - DoWork. Error: {ex.Message}.");
			}
		}

		private void CreateProducerAndConsumer(string queueName, int concurrentConsumerCount)
		{
			if (queueLists.ContainsKey(queueName))
				return;

			nodeRequestCounterQueues.Add(queueName, new ConcurrentStack<bool>());
			nodeControlManager.RegisterCounter(nodeRequestCounterQueues[queueName], RequestType.Queue, queueName);

			var ackMode = (AcknowledgementMode)_rrmConfiguration.AcknowledgementMode;
			_activeMqDynamicHandler.CreateSession(queueName, ackMode);
			_activeMqDynamicHandler.CreateProducer(queueName, MsgDeliveryMode.NonPersistent, _option.EnableProducerHealthCheck);

			for (int i = 0; i < concurrentConsumerCount; i++)
			{
				var nameWithIdx = $"{queueName}-{i}";
				_activeMqDynamicHandler.CreateShareConnection(_option.ConnectionUri, _option.QueueUserName, _option.QueuePassWord, true, nameWithIdx);
				_activeMqDynamicHandler.CreateSession(nameWithIdx, (AcknowledgementMode)_option.AcknowledgementMode, true);
				_activeMqDynamicHandler.CreateConsumer(queueName, delegate (IMessage message)
				{
					using var activity = message.AddConsumeMessageToTrace();
					
					if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
					{
						message.Acknowledge();
						_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
						return;
					}

					_generalListenerContainer.OnMessage(message);
				}, nameWithIdx, true);
			}

			queueLists.TryAdd(queueName, queueName);
		}

		private void SetStackCounters()
		{
			_generalListenerContainer.SetStackCounters(nodeRequestCounterQueues);
		}

		private List<string> GetQueueNames()
		{
			string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1")
													  .GetBytes(_option.QueueUserName + ":" + _option.QueuePassWord));
			var requestHeaders = new Dictionary<string, string[]>();
			requestHeaders.TryAdd("Authorization", new string[] { "Basic " + encoded });

			var qNames = new List<string>();
			foreach (var url in _option.GetQueuesUrl)
			{
				var queue = _httpRequestHandler.ProcessHttpRequest<QueueModel>(DispatcherMessageHttpReq.Set(HttpMethodType.Get,
														   _option.RequestTimeout, requestHeaders, url)).GetAwaiter().GetResult();

				if (queue != null && queue.Value != null && queue.Value.Any())
					qNames.AddRange(queue.Value.Select(a => a.ObjectName.Split(',')[1].Replace("destinationName=", "")));
			}

			if (qNames.Any())
				qNames = qNames.Distinct().ToList();

			return qNames;
		}

		public Task StopAsync(CancellationToken cancellationToken)
		{
			_logger.LogInformation("CheckActiveMqHostedService is stopping.");

			_timer?.Change(Timeout.Infinite, 0);

			return Task.CompletedTask;
		}

		public void Dispose()
		{
			_timer?.Dispose();
		}
	}
}
