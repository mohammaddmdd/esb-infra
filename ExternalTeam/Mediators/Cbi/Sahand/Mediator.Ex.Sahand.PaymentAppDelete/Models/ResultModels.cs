using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sahand.PaymentAppDelete.Models.SubModels;

namespace Mediator.Ex.Sahand.PaymentAppDelete.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItemWithValue> Errors { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public static Result SetSuccess(Message message, SuccessResponse successResponse)
        {
            if (message is null || successResponse is null)
                return null;

            return new Result()
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(successResponse)
            };
        }

        public static Result SetFailed(Message message, long trace, List<ErrorItemWithValue> errorItems, Response response = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = FailedResultData.Set(trace, response),
                Errors = errorItems is null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
