using Mediator.Ex.Sahand.CardUpdate.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sahand.CardUpdate
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataBase ResultData { get; set; }

        internal static Result SetSuccess(Message message, SahandSuccessResponse successResponse)
        {
            if (message == null || successResponse == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(successResponse.SuccesResult)
            };
        }

        internal static Result SetFailed(Message message, int trace, List<ErrorItem> errorItems)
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
