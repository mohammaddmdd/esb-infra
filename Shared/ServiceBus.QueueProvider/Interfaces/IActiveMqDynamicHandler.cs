using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.QueueProvider.Models;
using Spring.Messaging.Nms.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider.Interfaces
{
	public interface IActiveMqDynamicHandler : IExceptionListener
	{
		ConcurrentDictionary<string, IMessageProducer> MessageProducers { get; set; }
		ConcurrentDictionary<string, IMessageConsumer> MessageConsumers { get; set; }
		ConcurrentDictionary<string, ISession> Sessions { get; set; }
		ConcurrentDictionary<string, IAsyncMessageHelper> ResponseBuffer { get; set; }
		ConcurrentDictionary<string, IDestination> MessageDestinations { get; set; }
		ConcurrentDictionary<string, MessageListener> MessageConsumerListener { get; set; }
		string ShareConnecionName { get; set; }
		IMemoryCache MemoryCache { set; }
		//bool AutoStartup { set; }
		// bool IsRunning { get; }
		//bool Active { get; }
		string ClientId { set; get; }
		TimeSpan RecoveryInterval { set; }
		TimeSpan MaxRecoveryTime { set; }
		int MaxRetryOnExepion { set; }
		//TimeSpan RequestInsertWaitTime { set; }
		//bool IsUseMemoryCache { set; }
		AcknowledgementMode AckMode { set; }
		void OnException(Exception exception);
		bool IsRunning(string nameWithIndex);
		void CreateShareConnection(string connectionString, string username, string password, bool enableDistributionConsumers = false, string nameWithIndex = "");
		ISession CreateSession(string name, AcknowledgementMode acknowledgementMode, bool enableDistributionConsumers = false);
		void CreateConsumer(string name, MessageListener messageListener);
		void CreateConsumer(string name, MessageListener messageListener, string nameWithIndex, bool enableDistributionConsumers = false);
		IMessageConsumer CreateConsumer(string name);
		IMessageConsumer CreateConsumer(string name, string nameWithIndex, bool enableDistributionConsumers = false);
		IDestination GetDestination(string name);
		ISession GetSession(string name);
		IMessageConsumer GetConsumer(string name);
		IMessageProducer GetProducer(string name);
		Task<bool> ReplyToQueue(IQueueReplyMessage model);
		IMessageProducer CreateProducer(string name, MsgDeliveryMode deliveryMode, bool EnableHealthCheck = false);
		IDestination CreateDestination(string name);
		Task<bool> SendAsync(QueueMessage queueRequestModel, LogState? logState = LogState.Trace);
		Task<QueueResponse> SendSync(QueueMessage queueRequestModel, LogState? logState = LogState.Trace);
		Task<(bool, BatchTransaction)> SendRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model, MsgPriority Priority = MsgPriority.Normal);
		//Task<QueueResponse> SendRangeTrxToQueueSync(IQueueSendRangeTrxMessage queueRequestModel, MsgPriority Priority = MsgPriority.Normal);
		Task<(QueueResponse, BatchTransaction)> SendRangeTrxToQueueWithBatchTransactionSync(IQueueSendRangeTrxMessage queueRequestModel, MsgPriority Priority = MsgPriority.Normal);
		void ReleaseConsumerConnection();
		void ReleaseAmqObjects(List<string> excludedKeys = null);
		void ReleaseProducerDlqConnection();
		string GetNameWithIndex(string queueName, string queueId, int i);
	}
}
