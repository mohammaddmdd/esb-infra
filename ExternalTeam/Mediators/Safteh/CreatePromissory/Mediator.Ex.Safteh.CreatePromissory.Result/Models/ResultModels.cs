using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Safteh.CreatePromissory.Result.Shared;
using Mediator.Ex.Safteh.CreatePromissory.Result.Models.SubModels;

namespace Mediator.Ex.Safteh.CreatePromissory.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message, UnsignedIssuePdfInputRequest unsignedIssuePdfResult, CreatePromissoryInputRequest createPromissoryResult)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = SubModels.ResultData.Create(unsignedIssuePdfResult, createPromissoryResult)
            };
        }
    }
}
