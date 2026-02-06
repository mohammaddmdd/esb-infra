using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Shared;
using ResultData = Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> Errors { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create( Message message, Data response = null, List<ErrorItem> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.NoPersonFound,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                Errors = errors,
                ResultData = response != null ? ResultData.Create(response) : null
            };
        }
    }
}
