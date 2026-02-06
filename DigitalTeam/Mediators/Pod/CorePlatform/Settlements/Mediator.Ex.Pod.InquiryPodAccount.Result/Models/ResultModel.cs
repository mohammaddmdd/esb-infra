using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(ResultInquiry data)
        {
            if (data == null)
                return null;

            return new Result()
            {
                IsSuccess = data.IsSuccess,
                RsCode = data.RsCode,
                Message = data.Message,
                ResultData = ResultData.Create(data.ResultData)
            };
        }
    }
}