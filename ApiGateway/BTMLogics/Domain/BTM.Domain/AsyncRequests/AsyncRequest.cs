using System;
using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.Core.Business.Enums;


namespace BTM.Domain.AsyncRequests
{
    public class AsyncRequest
    {
        [Key]
        public string TrackerId { get; set; }
        public string TransactionIds { get; set; }
        public int State { get; set; }//RegisteredOrInProgress = 0, Compelete = 1, ReadyForRetry = 2
        public DateTime RegistrationDate { get; set; }
        public DateTime LastTryTime { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string CallbackUrl { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public ZoneType? RequestZone { get; set; }
        public string ExecutorZone { get; set; }
        public int ModuleApiId { get; set; }
        public int MaxTryTime { get; set; }// second
        public string AcceptableRsCodes { get; set; }
        public string AsyncQAddress { get; set; }
        public string QueueRequest { get; set; }
        public string RequestBody { get; set; }
        public int RetryCount { get; set; }
        public string ResponseBody { get; set; }
    }
}
