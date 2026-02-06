using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models.SubModels;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models
{
    public class ResponseTest
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataResponseTest ResultData { get; set; }
    }    
}
