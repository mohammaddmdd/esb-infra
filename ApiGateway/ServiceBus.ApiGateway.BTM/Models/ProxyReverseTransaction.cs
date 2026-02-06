using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class ProxyReverseTransaction: BaseModel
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
