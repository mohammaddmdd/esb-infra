using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.InquiryResultModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(InquiryResult data)
        {
            if (data == null)
                return null;

            return new Result()
            {
                IsSuccess = data.IsSuccess,
                ErrorList = data.ErrorList,
                Message = data.Message,
                RsCode = data.RsCode,
                ResultData = ResultData.Create(data.ResultData)
            };
        }
    }
}