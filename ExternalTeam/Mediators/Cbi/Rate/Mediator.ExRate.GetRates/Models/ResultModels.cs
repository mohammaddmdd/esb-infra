using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Rate.GetRates.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Rate.GetRates.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GetRatesResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, @return response)
        {
            if (message == null || response == null) 
                return null;

            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = GetRatesResultData.Set(response)
            };
        }
        public static Result CreateUnsuccess(Message message, List<ErrorItem> errors)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }
    }
}
