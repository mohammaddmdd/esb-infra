using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Shared;
using ResultData = Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels.ResultData;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response, List<ErrorItemWithValue> errors = null)
        {
            if (response == null || message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ErrorList = errors,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
