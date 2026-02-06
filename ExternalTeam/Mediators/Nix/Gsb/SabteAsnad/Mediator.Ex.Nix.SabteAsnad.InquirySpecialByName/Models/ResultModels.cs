using ResultData = Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Models.SubModels.ResultData;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Models.SubModels;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, InquirySpecialByNameResult response = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData =  ResultData.Set(response, traceId)
            };
        }
    }
}
