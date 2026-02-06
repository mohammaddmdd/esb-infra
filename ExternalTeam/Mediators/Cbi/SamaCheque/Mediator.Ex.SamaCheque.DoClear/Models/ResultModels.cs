using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.SamaCheque.DoClear.Models
{
    public interface IResultModel
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
        List<ErrorItem> ErrorList { get; set; }
        ResultData ResultData { get; set; }
    }

    public class Result : IResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static IResultModel CreateSuccess(Message message, DoClearResult response)
        {
            if (message == null || response == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(response)
            };
        }

        public static IResultModel CreateFailed(Message message, List<ErrorItem> errorList, DoClearResult response)
        {
            if (message == null || response == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ErrorList = errorList,
                ResultData = FailedResultData.Set(response)
            };
        }
    }
}
