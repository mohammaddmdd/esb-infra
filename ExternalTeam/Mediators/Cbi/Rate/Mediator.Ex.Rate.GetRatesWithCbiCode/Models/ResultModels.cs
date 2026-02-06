using Mediator.Ex.Rate.GetRatesWithCbiCode.Models.SubModels;
using Mediator.Ex.Rate.GetRatesWithCbiCode.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Rate.GetRatesWithCbiCode.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GetRatesWithCbiCodeResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, @return response)
        {
            if (message == null || response == null) return null;

            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = GetRatesWithCbiCodeResultData.Set(response)
            };
        }
        public static Result CreateUnsuccess(Message message, @return response, List<ErrorItem> errors = null)
        {
            if (message == null || response == null) return null;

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
