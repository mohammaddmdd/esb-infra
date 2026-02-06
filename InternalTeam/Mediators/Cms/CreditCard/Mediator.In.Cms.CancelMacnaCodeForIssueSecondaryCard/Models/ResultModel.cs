using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Cms.CancelMacnaCodeForIssueSecondaryCard.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, string macnaCode = null, string cardState = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(macnaCode, cardState)
            }.ToJson();
        }
    }
    public class Result
    {
        public string MacnaCode { get; set; }
        public string CardState { get; set; }
        public static Result Set(string macnaCode, string cardState)
        {
            return string.IsNullOrEmpty(macnaCode) || string.IsNullOrEmpty(cardState) ? null : new Result
            {
                MacnaCode = macnaCode,
                CardState = cardState
            };
        }
    }
}
