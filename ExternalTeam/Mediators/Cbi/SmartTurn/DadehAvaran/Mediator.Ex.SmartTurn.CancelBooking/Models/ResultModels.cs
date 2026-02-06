using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.SmartTurn.CancelBooking.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.SmartTurn.CancelBooking.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }

        internal static Result Create(Message message, List<ErrorItem> errors)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors
            };
        }
    }
}
