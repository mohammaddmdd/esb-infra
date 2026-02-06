using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Shaparak.Hub.RequestOtp.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Shaparak.Hub.RequestOtp.Models.SubModels.ResultData;

namespace Mediator.Shaparak.Hub.RequestOtp.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response, List<ErrorItemWithValue> errors)
        {
            if (response == null || message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ErrorList = errors,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
