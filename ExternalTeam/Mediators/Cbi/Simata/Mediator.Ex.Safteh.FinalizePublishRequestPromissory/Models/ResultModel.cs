using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message, Response response, long paymentId)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response, paymentId)
            };
        }

        internal static Result Create(Message message)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
            };
        }
    }
}
