using System;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class QueueRequestOption {
        public bool QueueManagerServiceEnabled { get; set; }
        public bool EnableQueueRequest { get; set; }
        public long QueueWatcherInterval { get; set; }
        public DateTime QueueWatcherStartTime { get; set; }
        public long MaxInpRocessRequests { get; set; }
        public int ReConnectionDelay { get; set; }
        public int WaitForUpdateBeforeProccess { get; set; }
        public int WaitForReciveMessage { get; set; }

        public void Set(QueueRequestOption queueRequest)
        {
            QueueManagerServiceEnabled = queueRequest.QueueManagerServiceEnabled;
            EnableQueueRequest = queueRequest.EnableQueueRequest;
            QueueWatcherInterval = queueRequest.QueueWatcherInterval;
            QueueWatcherStartTime = queueRequest.QueueWatcherStartTime;
            MaxInpRocessRequests = queueRequest.MaxInpRocessRequests;
            ReConnectionDelay = queueRequest.ReConnectionDelay;
            WaitForUpdateBeforeProccess = queueRequest.WaitForUpdateBeforeProccess;
            WaitForReciveMessage = queueRequest.WaitForReciveMessage;
        }

    }

}
