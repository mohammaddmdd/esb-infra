namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class IBMQueueRequestOption : IQueueRequestOption
    {
        public bool QueueManagerServiceEnabled { get; set; }
        public bool EnableQueueRequest { get; set; }
        public bool EnableDynamicallyCreateNewQueue { get; set; }
        public long QueueWatcherInterval { get; set; }
        public DateTime QueueWatcherStartTime { get; set; }
        public long MaxInpRocessRequests { get; set; }
        public int ReConnectionDelay { get; set; }
        public int WaitForUpdateBeforeProccess { get; set; }
        public int WaitForReciveMessage { get; set; }

        public void Set(IBMQueueRequestOption queueRequest)
        {
            QueueManagerServiceEnabled = queueRequest.QueueManagerServiceEnabled;
            EnableQueueRequest = queueRequest.EnableQueueRequest;
            EnableDynamicallyCreateNewQueue = queueRequest.EnableDynamicallyCreateNewQueue;
            QueueWatcherInterval = queueRequest.QueueWatcherInterval;
            QueueWatcherStartTime = queueRequest.QueueWatcherStartTime;
            MaxInpRocessRequests = queueRequest.MaxInpRocessRequests;
            ReConnectionDelay = queueRequest.ReConnectionDelay;
            WaitForUpdateBeforeProccess = queueRequest.WaitForUpdateBeforeProccess;
            WaitForReciveMessage = queueRequest.WaitForReciveMessage;
        }
    }
}


