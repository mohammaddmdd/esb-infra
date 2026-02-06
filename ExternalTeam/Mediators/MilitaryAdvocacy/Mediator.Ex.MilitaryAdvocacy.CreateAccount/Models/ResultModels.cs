using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.MilitaryAdvocacy.CreateAccount.Shares;

namespace Mediator.Ex.MilitaryAdvocacy.CreateAccount.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
            };
        }
    }
}
