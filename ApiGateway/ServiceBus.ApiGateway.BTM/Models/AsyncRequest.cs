using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.BTM.Models
{
  
    public class AsyncRequest
    {
        [Key]
        public string TrackerId { get; set; }
        public string TransactionIds { get; set; }
        public int State { get; set; }//Registered = 0, Compelete = 1
        public DateTime RegistrationDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string CallbackUrl { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public ZoneType RequestZone { get; set; }
        public int ModuleApiId { get; set; }
        public string ResponseBody { get; set; }
    }
}
