using Mediator.In.Core.IssueIlcCreditService.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.IssueIlcCreditService.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };
        }
    }
}
