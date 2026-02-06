namespace ServiceBus.QueueProvider.Contract.IBM
{
    public interface IIBMMessagingSterategy : IMessagingSterategy, IDisposable
    {
        bool CreateProducer(IQueueConfig config);
        bool CreateConsumer(IQueueConfig config, Action<object> OnMessage);
        List<(string nameWithIndex, IQueueConsumer consumer)> CreateBatchConsumer(IQueueConfig config);
        
        bool SendToProducerQueueName(IBMReplyMessage replyModel);
        void ReplyToDynamicQueueName(IBMReplyMessage replyModel);
    }
}
