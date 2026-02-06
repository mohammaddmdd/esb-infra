using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Dgt.BusinessAccount.Result.Models.SubModels;

namespace Mediator.Ex.Dgt.BusinessAccount.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataResponse ResultData { get; set; }
    }
}
