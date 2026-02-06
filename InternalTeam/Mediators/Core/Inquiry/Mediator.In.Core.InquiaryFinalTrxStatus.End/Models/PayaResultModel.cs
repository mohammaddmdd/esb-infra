using System.Collections.Generic;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models
{
    public class PayaResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<PayaResult> ResultData { get; set; }
    }

    public class PayaResult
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
        public string SrcTMBillNumber { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string ForeignState { get; set; }
        public string PersianState { get; set; }

    }
}
