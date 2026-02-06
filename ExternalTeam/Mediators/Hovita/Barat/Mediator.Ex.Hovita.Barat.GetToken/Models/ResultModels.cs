using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Hovita.Barat.GetToken.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Hovita.Barat.GetToken.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Hovita.Barat.GetToken.Models.SubModels.ResultData;
using System;

namespace Mediator.Ex.Hovita.Barat.GetToken.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }

        public static Result Set(Message message, RedisData redisData)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(redisData)
            };
        }
    }
}
