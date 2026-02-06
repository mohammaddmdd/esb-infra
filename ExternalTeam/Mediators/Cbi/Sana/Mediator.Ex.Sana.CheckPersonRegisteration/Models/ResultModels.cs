using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sana.CheckPersonRegisteration.Shared;
using ResultData = Mediator.Ex.Sana.CheckPersonRegisteration.Models.SubModels.ResultData;

namespace Mediator.Ex.Sana.CheckPersonRegisteration.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> Errors { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Response response, Message message, List<ErrorItem> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.NoPersonFound,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                Errors = errors,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
