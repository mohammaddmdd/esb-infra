using Newtonsoft.Json;
using Mediator.Ex.Cbi.QueryLimits.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Cbi.QueryLimits.Models.SubModels;
using ResultData = Mediator.Ex.Cbi.QueryLimits.Models.SubModels.IResultData;

namespace Mediator.Ex.Cbi.QueryLimits.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result SetSuccess(Message message, SuccessResponse response, List<ErrorItem> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = SuccessResultData.Set(response),
            };
        }

        public static Result SetUnSuccess(Message message, FailedResponse response, List<ErrorItem> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = FailedResultData.Set(response),
            };
        }
    }
}
