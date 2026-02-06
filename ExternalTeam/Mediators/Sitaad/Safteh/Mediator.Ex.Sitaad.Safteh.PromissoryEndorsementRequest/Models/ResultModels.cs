using System.Collections.Generic;
using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Models.SubModels;
using Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Info response = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
