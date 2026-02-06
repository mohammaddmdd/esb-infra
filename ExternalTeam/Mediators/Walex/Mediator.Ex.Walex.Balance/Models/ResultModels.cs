using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Walex.Balance.Models.SubModels.ResultData;
using Newtonsoft.Json;

namespace Mediator.Ex.Walex.Balance.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData Resultdata { get; set; }

        public static Result Create(Message message, Response response)
        {
            if (message is null || response is null) return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                Resultdata = ResultData.Set(response)
            };
        }

        public static Result Create(Message message, List<ErrorItem> errors = null)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors
            };
        }
    }
}
