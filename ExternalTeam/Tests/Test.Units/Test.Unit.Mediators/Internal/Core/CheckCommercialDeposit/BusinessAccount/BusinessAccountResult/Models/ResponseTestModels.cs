using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Internal.Core.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models
{
    public class ResponseTest
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataResponseTest ResultData { get; set; }
    }

    public class ResultDataResponseTest
    {
        public bool IsCommercialDeposit { get; set; }
    }
}
