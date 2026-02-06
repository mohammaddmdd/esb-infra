using ResultData = Mediator.Ex.SaftehV3Hovita.FetchDocument.Models.SubModels.ResultData;
using Mediator.Ex.SaftehV3Hovita.FetchDocument.Models.SubModels;
using Mediator.Ex.SaftehV3Hovita.FetchDocument.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.FetchDocument.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message, Info response)
        {
            if (message is null) return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
