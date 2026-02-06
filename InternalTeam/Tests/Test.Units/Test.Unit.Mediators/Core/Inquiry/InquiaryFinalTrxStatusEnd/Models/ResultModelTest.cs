using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Models
{
    public class ResultModelTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultDataModel ResultData { get; set; }
    }

    public class ResultDataModel
    {
        public string TransactionStatus { get; set; }
        public string ErrorMessege { get; set; }
        public string TransactionKind { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionCode { get; set; }
        public Result Result { get; set; }
    }

    public class Result
    {
        public List<SuccessBatchPaya> SuccessBatchPaya { get; set; }

        public List<UnSuccessBatchPaya> UnSuccessBatchPaya { get; set; }
    }

    public class SuccessBatchPaya
    {
        public string EndNew { get; set; }

        public decimal Amount { get; set; }

        public string DestinationIban { get; set; }

        public string TransactionId { get; set; }

        public string NewFormatState { get; set; }

        public bool IsSuccess { get; set; }
    }

    public class UnSuccessBatchPaya
    {
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
}
