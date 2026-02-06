using IResultData = Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Models.SubModels.IResultData;
using Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, Data data, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(data, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string traceId = null, Data data = null)
        {
            if (message is null) return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = UnSuccessResultData.Set(traceId, data)
            };
        }
    }
}
