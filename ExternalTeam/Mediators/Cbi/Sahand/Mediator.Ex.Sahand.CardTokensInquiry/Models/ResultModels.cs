using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sahand.CardTokensInquiry.Models.SubModels;
using System.Linq;

namespace Mediator.Ex.Sahand.CardTokensInquiry.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, SuccessResponse response)
        {
            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.CreateSuccessResult(response.Result),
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
                ErrorList = errorList == null || !errorList.Any() ? null : errorList
            };
        }
    }
}
