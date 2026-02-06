using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models
{
    public class Result
    {
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("ResultData",NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        [JsonProperty("ErrorList")]
        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, SuccessResponse response)
        {
            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.CreateSuccessResult(response.Result),
                ErrorList = null
            };
        }

        public static Result CreateUnsuccess(Message message, string trace, List<ErrorItem> errorList)
        {
            return new Result
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = UnsuccessResultData.CreateUnsuccessResult(trace),
                ErrorList = errorList
            };
        }
    }   
}
