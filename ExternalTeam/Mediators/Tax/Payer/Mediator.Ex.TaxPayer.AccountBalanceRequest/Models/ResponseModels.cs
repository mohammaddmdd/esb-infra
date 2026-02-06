using Mediator.Ex.TaxPayer.AccountBalanceRequest.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Models
{
    public class Response
    {        
        public int RsCode { get; set; }
        
        public string Message { get; set; }
        
        public bool IsSuccess { get; set; }
        
        public ResponseResult ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
