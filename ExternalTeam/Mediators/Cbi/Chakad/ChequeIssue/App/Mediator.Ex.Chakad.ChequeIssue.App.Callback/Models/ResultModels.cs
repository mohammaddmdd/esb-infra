using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChequeIssue.App.Callback.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 4315,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
