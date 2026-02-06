using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
	public class QueueConfiguration
	{
		public string ConnectionUri { get; set; }
		//public int MaxRetryAttempts { get; set; }
		public int InsertWaitTime { get; set; }
		public int PauseBetweenFailures { get; set; }
		public int TimeToLiveMilliSec { get; set; }
		public int AcknowledgementMode { get; set; }
		public string QueueUserName { get; set; }
		public string QueuePassWord { get; set; }
		public int SleepInBetweenRecoveryConnection { get; set; }
		public int MaxRecoveryTimeConnection { get; set; }
		public int MaxRetryOnExepion { get; set; }
		public int WaitOnExceptionRecoveryTime { get; set; }
		public bool IsQueueEnable { get; set; }
		//public bool IsUseMemoryCache { get; set; }
		public int SenderCareTime { get; set; }
		public int SyncTransactonCareTime { get; set; }
		public int RefreshConnectionRetryCount { get; set; }
		public string ExternalQueueDefaultUri { get; set; }
		public string ExternalQueueFailOverUri { get; set; }
		public bool EnableMultiWorkerProcess { get; set; }
		public int ProducerHealthCheckInterval { get; set; }
		public bool EnableProducerHealthCheck { get; set; }
		public int MaxIncomingRequestCount { get; set; }
		public int MaxIncomingRequestCheckingInterval { get; set; }
		public List<QueueExecutorZone> ExecutorZones { get; set; }
		public string SimulatorConnectionUri { get; set; }
		public List<string> GetQueuesUrl { get; set; }
		public Dictionary<string, JolokiaDto> Jolokia { get; set; }
		public string RequestTimeout { get; set; }
		public int JobPeriod { get; set; }
		public bool JobEnable { get; set; }
		public bool EnableDlqConsumer { get; set; }
		public bool? SendAckBeforeProcess { get; set; }
		public int ConcurrentConsumers { get; set; }


		public void Set(QueueConfiguration queue)
		{
			MaxRecoveryTimeConnection = queue.MaxRecoveryTimeConnection;
			ConnectionUri = queue.ConnectionUri;
			InsertWaitTime = queue.InsertWaitTime;
			PauseBetweenFailures = queue.PauseBetweenFailures;
			TimeToLiveMilliSec = queue.TimeToLiveMilliSec;
			AcknowledgementMode = queue.AcknowledgementMode;
			QueueUserName = queue.QueueUserName;
			QueuePassWord = queue.QueuePassWord;
			SleepInBetweenRecoveryConnection = queue.SleepInBetweenRecoveryConnection;
			MaxRecoveryTimeConnection = queue.MaxRecoveryTimeConnection;
			MaxRetryOnExepion = queue.MaxRetryOnExepion;
			WaitOnExceptionRecoveryTime = queue.WaitOnExceptionRecoveryTime;
			IsQueueEnable = queue.IsQueueEnable;
			SenderCareTime = queue.SenderCareTime;
			SyncTransactonCareTime = queue.SyncTransactonCareTime;
			RefreshConnectionRetryCount = queue.RefreshConnectionRetryCount;
			ExternalQueueDefaultUri = queue.ExternalQueueDefaultUri;
			ExternalQueueFailOverUri = queue.ExternalQueueFailOverUri;
			EnableMultiWorkerProcess = queue.EnableMultiWorkerProcess;
			ProducerHealthCheckInterval = queue.ProducerHealthCheckInterval;
			EnableProducerHealthCheck = queue.EnableProducerHealthCheck;
			MaxIncomingRequestCount = queue.MaxIncomingRequestCount;
			MaxIncomingRequestCheckingInterval = queue.MaxIncomingRequestCheckingInterval;
			ExecutorZones = queue.ExecutorZones;
			SimulatorConnectionUri = queue.SimulatorConnectionUri;
			GetQueuesUrl = queue.GetQueuesUrl;
			Jolokia = queue.Jolokia;
			RequestTimeout = queue.RequestTimeout;
			JobPeriod = queue.JobPeriod;
			JobEnable = queue.JobEnable;
			EnableDlqConsumer = queue.EnableDlqConsumer;
			SendAckBeforeProcess = queue.SendAckBeforeProcess;
			ConcurrentConsumers = queue.ConcurrentConsumers;
		}
	}

	public record JolokiaDto(string Url, string Username, string Password);
}
