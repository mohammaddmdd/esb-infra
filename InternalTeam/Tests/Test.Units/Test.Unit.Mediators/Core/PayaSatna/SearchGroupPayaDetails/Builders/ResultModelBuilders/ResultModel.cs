using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResultModelBuilders
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response, bool isSuccess)
        {
            return new Result()
            {
                IsSuccess = isSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}