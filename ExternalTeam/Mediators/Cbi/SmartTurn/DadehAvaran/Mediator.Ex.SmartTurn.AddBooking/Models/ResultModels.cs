using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.SmartTurn.AddBooking.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.SmartTurn.AddBooking.Models.SubModels.ResultData;

namespace Mediator.Ex.SmartTurn.AddBooking.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response)
        {
            if (message is null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response),
            };
        }
        internal static Result Create(Message message, List<ErrorItem> errors)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors,
            };
        }
    }
}