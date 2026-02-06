using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.CommandModels
{
    public class RestoreAsyncRequestCommand
    {
        public string RequestId { get; set; }
        public string ClientId { get; set; }
        public string AsyncQAddress { get; set; }
        public DateTime UptimeDate { get; set; }


    }
}
