using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models.SubModels;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }       

        public ResultData ResultData { get; set; }
    }
}
