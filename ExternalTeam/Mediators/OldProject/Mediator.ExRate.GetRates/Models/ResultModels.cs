using Mediator.Ex.Rate.GetRatesOld.Models.SubModels;
using Mediator.Ex.Rate.GetRatesOld.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Rate.GetRatesOld.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GetRatesResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(Message message, Response response, List<ErrorItem> errors = null)
        {
            if (message == null || response == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult ? GetRatesResultData.Set(response) : null
            };
        }
    }
}
