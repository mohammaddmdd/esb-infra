using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Shared;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        internal static object Create(GetBouncedChequesByPersonInfoResult response, Message message, List<ErrorItem> errorList)
        {
            if (message == null) return null;
            return new Result
            {
                ErrorList = errorList,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult
                ? SuccessResultData.Create(response)
                : UnsuccessResultData.Create(response)
            };
        }
    }
}
