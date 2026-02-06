using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Nix.Stamp.BuyStamp.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Nix.Stamp.BuyStamp.Models.SubModels;
using ResultData = Mediator.Ex.Nix.Stamp.BuyStamp.Models.SubModels.ResultData;


namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, long trackingCode, Data data = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(data, trackingCode, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, long trackingCode, Data data = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(data, trackingCode, traceId)
            };
        }
    }
}
