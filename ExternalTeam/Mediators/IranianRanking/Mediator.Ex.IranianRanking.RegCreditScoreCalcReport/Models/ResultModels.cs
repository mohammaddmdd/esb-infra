using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.IranianRanking.RegCreditScoreCalcReport.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response = null, List<ErrorItem> errors = null)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = (message.RsCode == 1 || message.RsCode == 4952),
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors,
                ResultData = SubModels.ResultData.Set(response)
            };
        }


    }
}
