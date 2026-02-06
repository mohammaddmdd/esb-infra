using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models.SubModels;
using ESBResultData = Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models.SubModels.ResultData;

namespace Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, Response response)
        {
            if (message is null || response is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ESBResultData.Create(response)
            };
        }
        public static Result CreateUnsuccess(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = MainResultData.Create()
            };
        }
    }
}
