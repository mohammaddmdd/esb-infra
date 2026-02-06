using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CyberCardTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string ReferenceNumber { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

    }
}
