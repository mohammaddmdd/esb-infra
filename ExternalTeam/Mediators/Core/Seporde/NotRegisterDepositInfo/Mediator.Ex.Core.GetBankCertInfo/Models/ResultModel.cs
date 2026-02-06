using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Core.GetBankCertInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        List<ErrorItemWithValue> ErrorList { get; set; }
    }

    public class SuccessResult: Result
    {       
        public ResultData ResultData { get; set; }

        internal static Result Create(Response response, Message message)
        { 
            return new SuccessResult
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess =true,
                ResultData = ResultData.Set(response?.NotRegisterDepositInfoVO)
            };
        }       
    }

    public class FailedResult: Result
    {       
       
        internal static Result Create(Message message)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false
            };
        }
    }
}
