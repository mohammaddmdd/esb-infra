using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public static Result Create(Message message)
        {            
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,                
            };
        }
    }
}
