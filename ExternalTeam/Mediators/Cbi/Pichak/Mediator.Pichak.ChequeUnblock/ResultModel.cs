using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pichak.ChequeUnblock
{
    public interface IResultModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class ResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static IResultModel Create(Message message,string traceId)
        {
            if (message == null)
                return null;
            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode==1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(traceId)
            };
        }

        internal static IResultModel CreateFailed(Message message, string traceId)
        {
            if (message == null)
                return null;
            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = ResultData.Set(traceId)
            };
        }

        internal static IResultModel CreateFailed(Message rootMessage, Message errorMessage, PichackFailedValidationResponseModel failedValidationResponseModel, string traceId)
        {
            if (failedValidationResponseModel == null)
                return null;
            var errorList = failedValidationResponseModel.errorMessage?
                     .Where(x => !x.Key.Trim().Contains(' '))
                     ?.Select(x => new ErrorItem
                     {
                         ParamName = x.Key.Split('.').Last(),
                         Code = errorMessage.RsCode,
                         ParamPath = x.Key,
                         Desc = errorMessage.FaMessage
                     })?.ToList();

            return new ResultModel
            {
                RsCode = rootMessage.RsCode,
                IsSuccess = false,
                Message = rootMessage.FaMessage,
                ResultData = ResultData.Set(traceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class ResultData
    {
        public string RequestTraceId { get; set; }

        public static ResultData Set(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;
            return new ResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
