using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishRequest.Shared;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishRequest.Models.SubModels;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishRequest.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response,int version)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = version == (int)VersionType.V2 ? ResultDataV2.Create(response) : ResultDataV1.Create(response)
            };
        }
    }
}