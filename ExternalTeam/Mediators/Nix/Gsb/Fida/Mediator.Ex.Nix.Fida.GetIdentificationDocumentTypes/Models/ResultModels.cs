using ResultData = Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models.SubModels.ResultData;
using Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, ResultResponse response, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string traceId = null)
        {
            if (message is null) return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = ResultData.CreateUnSuccess(traceId)
            };
        }
    }
}

