using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.VerifySentCode.Model
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(Message message, string verified = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = string.IsNullOrEmpty(verified) ? null : Result.Set(verified)
            }.ToJson();
        }
    }
    public class Result
    {
        public string Verified { get; set; }
        public static Result Set(string verified)
        {
            return new Result
            {
                Verified = verified
            };
        }
    }
}
