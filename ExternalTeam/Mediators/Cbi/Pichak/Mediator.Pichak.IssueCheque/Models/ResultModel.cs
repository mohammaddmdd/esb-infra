using System.Collections.Generic;
using Mediator.Pichak.IssueCheque.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.Pichak.IssueCheque.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public ResultData ResultData { get; set; }

        public static Result CreateResponse(Message message, string traceId)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)ResultCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultData
                {
                    RequestTraceId = traceId
                }
            };
        }
      
        public static Result CreateFailedResponse(FailedValidationResponse failedResponse, Message validationMessage, Message message, string traceId)
        {
            var errorList = failedResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = validationMessage.FaMessage,
                    Code = validationMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorList != null && errorList.Any() ? errorList : null,
                ResultData = new ResultData
                {
                    RequestTraceId = traceId
                }
            };
        }
    }

    public class ResultData
    {
        public string RequestTraceId { get; set; }
    }
}
