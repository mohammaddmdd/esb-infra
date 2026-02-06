using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels;
using ResultData = Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels.ResultData;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result CreateSuccess(Message message, string requestTraceId, Response response)
        {
            if (message == null || response == null)
                return null;

            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.Create(requestTraceId, response)
            };
        }
        internal static Result CreateUnsuccess(Message message, string requestTraceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(requestTraceId)
            };
        }
        public static Result CreateUnsuccess(Message message, string requestTraceId, List<ErrorItem> errors)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors,
                ResultData = ResultData.Create(requestTraceId)
            };
        }
    }
}
