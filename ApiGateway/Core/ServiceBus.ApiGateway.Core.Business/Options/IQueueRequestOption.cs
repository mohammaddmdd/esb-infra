namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public interface IQueueRequestOption
    {
        public bool QueueManagerServiceEnabled { get; set; }
        public bool EnableQueueRequest { get; set; }
        public long QueueWatcherInterval { get; set; }
        public DateTime QueueWatcherStartTime { get; set; }
        public long MaxInpRocessRequests { get; set; }
        public int ReConnectionDelay { get; set; }
        public int WaitForUpdateBeforeProccess { get; set; }
        public int WaitForReciveMessage { get; set; }
    }
}


