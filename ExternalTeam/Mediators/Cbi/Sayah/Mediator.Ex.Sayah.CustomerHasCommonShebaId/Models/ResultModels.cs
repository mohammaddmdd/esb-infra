using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sayah.CustomerHasCommonShebaId.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models.SubModels.ResultData;

namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(Message message, CustomerHasCommonShebaIdResult response = null, List<ErrorItem> errors = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response),
                ErrorList = errors
            };
        }
    }
}
