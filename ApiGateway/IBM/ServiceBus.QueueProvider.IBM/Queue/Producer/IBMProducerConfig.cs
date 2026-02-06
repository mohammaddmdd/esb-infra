using IBM.XMS;

namespace ServiceBus.QueueProvider.IBM.Queue.Producer
{
    internal class IBMProducerConfig
    {
        public string QueueName { get; set; }
        public AcknowledgeMode AcknowledgeMode { get; set; } = AcknowledgeMode.ClientAcknowledge;

        public IBMProducerConfig Clone(string queuename)
        {
            return new IBMProducerConfig
            {
                QueueName = queuename,
                AcknowledgeMode = AcknowledgeMode,
            };
        }
    }
}
