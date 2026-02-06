using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.GradualRequest.Models.SubModels;
using System.Collections.Generic;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.GradualRequest.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Safteh.GradualRequest.Shared;

namespace Mediator.Ex.Sitaad.Safteh.GradualRequest.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public List<string> ErrorList { get; set; }
        public static Result Create(Message message, Info response = null)
        {
            if (message is null)
                return null;
            var isSuccess = message.RsCode == (int)RsCodeType.SuccessResult;
            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = isSuccess,
                Message = message.FaMessage,
                ResultData = isSuccess ? EsbResultData.CreateSuccess(response) : EsbResultData.CreateUnsuccess(response),
            };
        }
    }
}