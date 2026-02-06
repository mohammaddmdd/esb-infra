using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models.SubModels;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }

}
