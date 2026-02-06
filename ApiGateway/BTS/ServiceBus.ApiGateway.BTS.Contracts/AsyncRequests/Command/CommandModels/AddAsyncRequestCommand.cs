using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.CommandModels
{
    public class AddAsyncRequestCommand
    {
        public string TrackerId { get; set; }
        public string TransactionIds { get; set; }
        public int State { get; set; }//Registered = 0, Compelete = 1, ReadyForExecution = 2, Executing = 3
        public DateTime RegistrationDate { get; set; }
        public DateTime RestoreDate { get; set; }
        public string CallbackUrl { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public int ModuleApiId { get; set; }
        public string RequestId { get; set; }
        public string RequestUrl { get; set; }
        public int ClientId { get; set; }
        public int RequestTimeOut { get; set; }
        public string RequestBody { get; set; }
        public int MaxTryTime { get; set; }// second
        public List<string> AcceptableRsCodes { get; set; }
        public string AsyncQAddress { get; set; }
        public QueueRequestMessageModel QueueRequest { get; set; }
        public bool BypassTrxDate { get; set; } = false;

    }
}
