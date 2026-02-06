using Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Shares;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData = Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models.SubModels.ResultData;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, Response response)
        {
            if (message is null || response is null) return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
        public static Result CreateUnsuccess(Message message)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
