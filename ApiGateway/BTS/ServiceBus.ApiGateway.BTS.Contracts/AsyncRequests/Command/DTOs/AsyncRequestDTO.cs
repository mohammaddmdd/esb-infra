using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.DTOs
{
    public class AsyncRequestDTO
    {
        public string TrackerId { get; set; }
        public string TransactionIds { get; set; }
        public int State { get; set; }//Registered = 0, Complete = 1
        public DateTime RegistrationDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string CallbackUrl { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public int ModuleApiId { get; set; }

        
    }

}
