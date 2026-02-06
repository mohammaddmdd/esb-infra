using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.SelfCallUnBlockAmount.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string TransactionDate { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
