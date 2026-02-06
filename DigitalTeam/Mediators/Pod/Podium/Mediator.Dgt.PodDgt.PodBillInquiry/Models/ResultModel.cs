using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response, ResponseInnerResult innerData , bool iSuccess)
        {
            if (message == null)
                return null;

            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = iSuccess,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response, innerData)
            };
        }        
    }
}
