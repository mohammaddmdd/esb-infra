using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.ChequeIssue.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, string requestTraceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(requestTraceId)
            };
        }
        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
        public static Result SetFailedResponse(FailedValidationResponse failedResponse, Message errorMessage, Message message, string requestTraceId)
        {
            var errorList = failedResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = errorMessage.FaMessage,
                    Code = errorMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorList != null && errorList.Any() ? errorList : null,
                ResultData = ResultData.Set(requestTraceId)
            };
        }
    }
}
