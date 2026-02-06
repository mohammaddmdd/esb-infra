using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Pod.InquiryPodAccount.Models.ResultModels.ResultData;

namespace Mediator.Ex.Pod.InquiryPodAccount.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            if (message == null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(response)
            };
        }
        internal static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }
}
