using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.In.SSO.DigitalSignatureRequest.Result.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, InputRequest inputRequest)
        {
            if (message == null || inputRequest == null) return null;

            return new Result
            {
                IsSuccess = inputRequest.IsSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
