using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Samat.NotSendingFacilityRepayment.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public static Result Create(Message message)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }
}
