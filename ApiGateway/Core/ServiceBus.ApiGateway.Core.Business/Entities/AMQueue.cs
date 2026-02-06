using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
	public class AMQueue
	{
		public AMQueue()
		{
			if (Id == Guid.Empty)
				Id = Guid.NewGuid();

			AMQueueNodes = new List<AMQueueNode>();
		}
		public Guid Id { get; set; }
		public string InBondQueueName { get; set; }
		public string OutBondQueueName { get; set; }
		public string CorrellationName { get; set; }
		public string InEndPointAddress { get; set; }
		public string OutEndPointAddress { get; set; }
		public int ConcurrentConsumerCount { get; set; }
		public bool Enabled { get; set; }
		public DateTime LastModifiedDate { get; set; }
		public string InUserName { get; set; }
		public string InPassword { get; set; }
		public string OutUserName { get; set; }
		public string OutPassword { get; set; }
		public MessageDeliveryMode MsgDeliveryMode { get; set; }
		public AckMode AcknowledgementMode { get; set; }
		public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
		public int MaxIncomingRequestCount { get; set; }
		public int MaxIncomingRequestCheckingInterval { get; set; }
		public bool IsBatch { get; set; }
		//public BatchStrategy? BatchStrategy { get; set; }
		public int MaxCount { get; set; }
		public int MaxTime { get; set; }
		public bool EnableDlqConsumer { get; set; }
		public bool EnableCheckingDuplicateMsg { get; set; }
		public int DuplicateMsgCheckingInterval { get; set; }
		public string ExecutorZone { get; set; }

		public virtual List<AMQueueNode> AMQueueNodes { get; set; }

	}
}
