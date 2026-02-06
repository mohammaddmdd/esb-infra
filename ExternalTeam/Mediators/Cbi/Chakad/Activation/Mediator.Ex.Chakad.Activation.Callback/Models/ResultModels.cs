using Mediator.Ex.Chakad.Activation.Callback.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.Activation.Callback.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SignatureReceived,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
