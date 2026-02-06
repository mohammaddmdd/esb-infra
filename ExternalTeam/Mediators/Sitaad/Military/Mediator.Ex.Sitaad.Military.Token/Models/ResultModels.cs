using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Military.Token.Models.SubModels;
using ResultData = Mediator.Ex.Sitaad.Military.Token.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Military.Token.Shared;

namespace Mediator.Ex.Sitaad.Military.Token.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, RedisData redisData)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.SetFromRedis(redisData)
            };
        }

        public static Result Set(Message message, Data response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = response != null ? ResultData.SetFromResponse(response) : null
            };
        }
    }
}
