using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.QueueProvider.Contract.IBM
{
    public class IBMConfig : IQueueConfig
    {
        public string QueueId { get; set; }
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
        public int AckMode { get; set; }
        public bool IsBatch { get; set; }
        public int MaxCount { get; set; }
        public int IncommingCheckInterval { get; set; }
        public int MaxIncomingRequest { get; set; }
        public int ConsumerConcurrentCount { get; set; }
        public int MaxTime { get; set; }
        public string CorrellationName { get; set; }
        public string QueueName { get; set; }
        //public int MsgDelivery { get; set; }
        public bool Transactioned { get; set; } = false;
        public int MaxReconnectionRetryCount { get; set; }

        public string DefaultMethod { get; set; }
        public string DefaultRoute { get; set; }
        public string DefaultAcceptVersion { get; set; }
        public string DefaultContentType { get; set; }

		public int DuplicateMsgCheckingInterval { get; set; }
		public bool EnableCheckingDuplicateMsg { get; set; }
	}

}
