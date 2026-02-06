using System.Collections.Generic;

namespace Mediator.In.Core.InquiryPayaWithTransactionId.Order.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ResultData> ResultData { get; set; }

    }
    public class ResultData
    {
        public string RefrenceNumber { get; set; }
        public string TransactionDateTime { get; set; }
        public string Amount { get; set; }
        public string BankSwiftCode { get; set; }
        public string State { get; set; }
        public string BranchCode { get; set; }
    }
}
