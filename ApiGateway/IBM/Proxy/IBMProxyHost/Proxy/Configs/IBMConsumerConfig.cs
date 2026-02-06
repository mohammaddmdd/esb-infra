using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.QueueProvider.Contract.IBM;

namespace IBMProxy.Configs
{
    public class IBMConsumerConfig : IConsumerConfig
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
        public IBMConnectionConfig ConnectionConfig { get; set; }

        public string DefaultMethod { get; set; }
        public string DefaultRoute { get; set; }
        public string DefaultAcceptVersion { get; set; }
        public string DefaultContentType { get; set; }
        public int DuplicateMsgCheckingInterval { get; set; }
        public bool EnableCheckingDuplicateMsg { get; set; }

        public string QueuenameForNodeControlManager => _queuenameForNodeControlManager;
        public string Queuename
        {
            get => _queuename;
            set
            {
                _queuename = value;
                _queuenameForNodeControlManager = $"IBM_{value}";
            }
        }

        private string _queuenameForNodeControlManager;
        private string _queuename;

    }
}
