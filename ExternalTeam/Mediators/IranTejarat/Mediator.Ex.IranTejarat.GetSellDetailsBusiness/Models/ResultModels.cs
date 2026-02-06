using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models.SubModels;
using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, GetSellDetailsBusinessResponse response, string oldDateFormat, string newDateFormat, ILogger logger)
        {
            if (message == null) return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = SubModels.ResultData.Set(response, oldDateFormat, newDateFormat, logger)
            };
        }
    }
}
