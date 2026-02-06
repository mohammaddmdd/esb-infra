using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Shared;
using ResultData = Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models.SubModels.ResultData;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, string image = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = ResultData.Set(image, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ResultData = ResultData.Set(null, traceId)
            };
        }
    }
}
