using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.NotifyCalculator.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
