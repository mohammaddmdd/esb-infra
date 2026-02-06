using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sahand.CardChangeState.Models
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

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static IResultModel CreateSuccessResponse(Message message, SuccessResponse sahandSuccessResponse)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(sahandSuccessResponse.Result)
            };
        }
        internal static Result CreateFailedResponse(Message message, string trace, List<ErrorItem> errorItems)
        {
            if (message == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = FailedResultData.Set(trace),
                ErrorList = errorItems == null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
