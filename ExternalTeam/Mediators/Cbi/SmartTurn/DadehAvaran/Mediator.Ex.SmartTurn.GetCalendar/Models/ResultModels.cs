
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.SmartTurn.GetCalendar.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.SmartTurn.GetCalendar.Models.SubModels.ResultData;

namespace Mediator.Ex.SmartTurn.GetCalendar.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }


        public static Result Create(Message message, Response model = null, List<ErrorItem> errors = null)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(model),
                ErrorList = errors,
            };
        }
    }
}
