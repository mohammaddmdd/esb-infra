using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Post.GetToken.Models.SubModels;
using ResultData = Mediator.Ex.Sitaad.Post.GetToken.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Post.GetToken.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItems> ErrorList { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, FailedResponse response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = response?.ErrorDescription ?? message.FaMessage
            };
        }

        public static Result Create(Message message, Data response)
        {
            if (message is null || response is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }

        public static Result Create(Message message, RedisData redisData)
        {
            if (message is null || redisData is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(redisData)
            };
        }
    }
}
