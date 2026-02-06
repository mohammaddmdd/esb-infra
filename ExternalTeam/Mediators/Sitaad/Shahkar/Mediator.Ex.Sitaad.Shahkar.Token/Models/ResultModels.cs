using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Shahkar.Token.Models.SubModels;

namespace Mediator.Ex.Sitaad.Shahkar.Token.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result Set(Message message, RedisData redisData)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = SubModels.ResultData.SetFromRedis(redisData)
            };
        }

        public static Result Set(Message message, Response response)
        {
            if (message is null || response is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = SubModels.ResultData.SetFromResponse(response)
            };
        }        
    }
}
