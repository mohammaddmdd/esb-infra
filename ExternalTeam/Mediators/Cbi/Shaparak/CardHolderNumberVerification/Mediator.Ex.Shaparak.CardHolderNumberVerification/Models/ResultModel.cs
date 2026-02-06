using Mediator.Ex.Shaparak.CardHolderNumberVerification.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static Result Create(Response response, Message message, List<ErrorItemWithValue> errorList)
        {
            return new Result
            {
                IsSuccess = message.RsCode == (int)ResultCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response),
                ErrorList = errorList
            };
        }
    }   
}
