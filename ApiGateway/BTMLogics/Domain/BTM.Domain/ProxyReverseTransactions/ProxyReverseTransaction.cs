using System;
using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.ProxyReverseTransactions
{
    public class ProxyReverseTransaction : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public string RequestUrl { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public string RequestZone { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
    }
}
