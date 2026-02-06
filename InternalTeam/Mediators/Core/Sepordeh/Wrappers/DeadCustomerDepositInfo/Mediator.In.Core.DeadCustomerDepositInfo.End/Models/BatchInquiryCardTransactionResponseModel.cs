using System.Collections.Generic;

namespace Mediator.In.Core.DeadCustomerDepositInfo.End.Models
{
    public class BatchInquiryCardTransactionResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<Result> ResultData { get; set; }
    }

    public class Result
    {
        public string TransactionDate { get; set; }

        public string TransactionTime { get; set; }

        public string CardNumber { get; set; }

        public string TransactionTypeName { get; set; }

        public string Amount { get; set; }

        public string BankAcquireName { get; set; }

        public string TerminalId { get; set; }

        public string SecondCardNumber { get; set; }

        public string TransactionSequenceCounter { get; set; }

        public string RefrenceId { get; set; }

        public string ResultName { get; set; }
    }
}
