using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class CyberCardTransaction : BaseTransactionModel
    {
        public string ReferenceNumber { get; set; }
        public string ErrorCode { get; set; }
    }
}
