using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class GroupPaymentTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public bool? AutoContinue { get; set; }
        public bool? IsAutoVerify { get; set; }
        public long? ThresholdAmount { get; set; }
        public string CustomerNumber { get; set; }
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string SourceDepositCommission { get; set; }
        public long? LineCount { get; set; }
        public int? ErrorCount { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public ProgressState ProgressState { get; set; }
        public GroupPymentJobState JobState { get; set; }
        public string RecordErrorsList { get; set; }
        public string DiscountPercent { get; set; }
        public string SourceFilePath { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public long TotalAmount { get; set; }
        public string Billnumber { get; set; }
    }
}
