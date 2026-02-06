using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.AcceptCheque.Models
{
    public interface IResultModel
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }
   
    public class Result : IResultModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public PureResultData ResultData { get; set; }
        
        public static IResultModel CreateSuccess(Message message, string requestTraceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = PureResultData.Set(requestTraceId)
            };
        }

        public static IResultModel CreateFailed(Message message, string requestTraceId)
        {
            if (message == null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = PureResultData.Set(requestTraceId)
            };
        }

        public static IResultModel CreateFailed(Message rootMessage, Message errorMessage, PichackFailedValidationResponse failedValidationResponseModel, string requestTraceId)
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

            return new Result
            {
                RsCode = rootMessage.RsCode,
                IsSuccess = false,
                Message = rootMessage.FaMessage,
                ResultData = PureResultData.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class PureResultData
    {
        public string RequestTraceId { get; set; }

        public static PureResultData Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId)) return null;

            return new PureResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }
}
