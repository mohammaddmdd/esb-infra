using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.CancelCheque.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static Result CreateResponse(Message message, string traceId)
        {
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    RequestTraceId = traceId
                }
            };
        }

        public static Result CreateFailedResponse(FailedValidationResponse failedResponse, Message validationMessage, Message message, string traceId)
        {
            var errorList = failedResponse.errorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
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
