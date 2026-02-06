using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResultModels
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response, ResponseInquiryDebitResult inquiryDebitResult = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response, inquiryDebitResult)
            };
        }
    }
}
