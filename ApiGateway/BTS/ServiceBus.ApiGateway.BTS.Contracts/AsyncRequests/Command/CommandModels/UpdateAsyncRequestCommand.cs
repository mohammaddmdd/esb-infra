using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.CommandModels
{
    public class UpdateAsyncRequestCommand
    {
        public string TrackerId { get; set; }
        public int State { get; set; }//Registered = 0, Complete = 1
        public DateTime? CompleteDate { get; set; }
        public string ResponseBody { get; set; }
        public string RequestId { get; set; }
    }
}