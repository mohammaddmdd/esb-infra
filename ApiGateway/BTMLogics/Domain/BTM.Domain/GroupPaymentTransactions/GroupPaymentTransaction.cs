using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace BTM.Domain.GroupPaymentTransactions
{
    public class GroupPaymentTransaction : BaseTransactionModel
    {
        public string CustomerNumber { get; set; }
        public long? LineCount { get; set; }
        public int? ErrorCount { get; set; }
        public ProgressState ProgressState { get; set; }
        public GroupPymentJobState JobState { get; set; }
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string DiscountPercent { get; set; }
        public string SourceDepositCommission { get; set; }
        public long? ThresholdAmount { get; set; }
        public bool? AutoContinue { get; set; }
        public bool? IsAutoVerify { get; set; }
        public string RecordErrorsList { get; set; }
        public string Checksum { get; set; }
        public string FileName { get; set; }
        public string DestinationFilePath { get; set; }
        public string SourceFilePath { get; set; }
        public int RetryCount { get; set; }
        public long TotalAmount { get; set; }
        public string Billnumber { get; set; }
        public string Description { get; set; }

    }
}
