
using Mediator.Ex.TaxPayer.BankTransactions.Order.Models.SubModels;

namespace Mediator.Ex.TaxPayer.BankTransactions.Order.Models
{
    public class InputRequestBase
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public InputDetailBase ResultData { get; set; }

    }

    public class InputRequest: InputRequestBase
    {        
        public InputDetail ResultData { get; set; }
    }
}
