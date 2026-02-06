using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Macna.PersonCreditInfo.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        internal static Result CreateSuccess(Message message, SuccessResult response, long? traceId)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SubModels.ResultData.Create(response, traceId)
            };
        }

        internal static Result CreateUnsuccess(Message message, long? traceId, List<ErrorItemWithValue> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors.AnyNotNull() ? errors : null,
                ResultData = UnSuccessResultData.Create(traceId)
            };
        }
    }
}
