using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Shares;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels;
using ResultData = Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels.ResultData;

namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, ResponseData data, string requestId)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.CreateSuccess(data, requestId)
            };
        }

        public static Result CreateUnSuccess(Message message, string requestId, long? response, string result, string comment)
        {
            if (string.IsNullOrWhiteSpace(requestId) || string.IsNullOrWhiteSpace(comment) || response is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.CreateUnSuccess(requestId, response, result, comment)
            };
        }
    }
}
