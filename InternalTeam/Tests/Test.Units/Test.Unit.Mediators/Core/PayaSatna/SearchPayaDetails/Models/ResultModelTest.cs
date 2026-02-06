using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Models
{
    public class ResultModelTest
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<Result> ResultData { get; set; }
        
    }

    public class Result
    {
        public string RefrenceNumber { get; set; }
        public string ExecutionDate { get; set; }
        public string TransactionDateTime { get; set; }
        public string Amount { get; set; }
        public string BankSwiftCode { get; set; }
        public string State { get; set; }
        public string BranchCode { get; set; }
        public string SourceIban { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DestinationIban { get; set; }
        public string SourceComment { get; set; }
        public string AccountName { get; set; }
        public string NewFormatState { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankName { get; set; }
        
    }
}
