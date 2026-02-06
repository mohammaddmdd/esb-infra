using System;
using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.Transactions
{
    public class BtmExceptionPool : BaseModel 
    { 
        [Key]
        public string Id { get; set; }
        public string RequestId { get; set; }
        public string Body { get; set; }
        public string Properties { get; set; }
        public string CorrelationID { get; set; }
    }
}
