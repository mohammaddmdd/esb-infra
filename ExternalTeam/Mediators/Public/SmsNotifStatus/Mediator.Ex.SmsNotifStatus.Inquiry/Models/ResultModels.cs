using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.SmsNotifStatus.Inquiry.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ESBResultData = Mediator.Ex.SmsNotifStatus.Inquiry.Models.SubModels.ResultData;

namespace Mediator.Ex.SmsNotifStatus.Inquiry.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ESBResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ESBResultData.Create(response)
            };
        }
    }
}
