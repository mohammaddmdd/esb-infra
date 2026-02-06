using Mediator.Pichak.FollowUpInquiry.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Pichak.FollowUpInquiry.Models
{
    public interface IResult
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
        List<ErrorItem> ErrorList { get; set; }
    }

    public class Result : IResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public static IResult CreateSuccess(Message message, SuccessResponse pichakResponse, string requestTraceId)
        {
            if (message == null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(pichakResponse, requestTraceId)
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
                ResultData = UnSuccessResultData.Set(requestTraceId)
            };
        }

        public static IResult CreateFailed(Message rootMessage, Message errorMessage, FailedValidationResponse failedValidationResponse, string requestTraceId)
        {
            if (failedValidationResponse == null)
                return null;
            var errorList = failedValidationResponse.ErrorMessage?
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
                ResultData = UnSuccessResultData.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }
}
