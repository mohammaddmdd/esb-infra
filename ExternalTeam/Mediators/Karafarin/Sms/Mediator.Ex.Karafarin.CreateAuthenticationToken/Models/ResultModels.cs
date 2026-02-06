
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Karafarin.CreateAuthenticationToken.Shares;
using Mediator.Ex.Karafarin.CreateAuthenticationToken.Models.SubModels;
using ESBResultData = Mediator.Ex.Karafarin.CreateAuthenticationToken.Models.SubModels.ResultData;

namespace Mediator.Ex.Karafarin.CreateAuthenticationToken.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ESBResultData ResultData { get; set; }

        internal static Result Set(Message message, RedisData redisData)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ESBResultData.CreateFromRedis(redisData)
            };
        }

        internal static Result Set(Message message, Response response)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ESBResultData.Create(response)
            };
        }
    }
}
