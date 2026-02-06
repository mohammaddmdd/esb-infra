using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.TransferCheque.Models
{
    public interface IResult
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }

    public class Result : IResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static IResult CreateSuccess(Message message, Response pichakResponse, string requestTraceId)
        {
            if (message == null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(requestTraceId, pichakResponse)
            };
        }

        public static IResult CreateFailed(Message message, string requestTraceId)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(requestTraceId)
            };
        }

        public static IResult CreateFailed(Message rootMessage, Message errorMessage, FailedValidationResponse failedValidationResponse, string requestTraceId)
        {
            if (failedValidationResponse == null)
                return null;
            var errorList = failedValidationResponse.errorMessage?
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
                IsSuccess = false,
                RsCode = rootMessage.RsCode,
                Message = rootMessage.FaMessage,
                ResultData = ResultData.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class ResultData
    {
        public string RequestTraceId { get; set; }
        public int? ResultCode { get; set; }

        public static ResultData Set(string requestTraceId, Response pichakResponse)
        {
            if (pichakResponse == null)
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId,
                ResultCode = pichakResponse.resultCode
            };
        }

        public static ResultData Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }
}
