using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.CancelFullBlockDeposit.Models
{
    public class UnblockCustomerAccountResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public object ResultData { get; set; }
    }
}
