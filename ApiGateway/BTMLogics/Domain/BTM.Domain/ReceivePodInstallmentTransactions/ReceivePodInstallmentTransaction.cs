using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.ReceivePodInstallmentTransactions
{
    public class ReceivePodInstallmentTransaction : BaseTransactionModel
    {
        public long Amount { get; set; }
        public string SourceAccount { get; set; }
        public string InterestSourceAccount { get; set; }
        public string TransactionCode { get; set; }
        public string EffectiveDate { get; set; }
        public string FileNumber { get; set; }
        public string Type { get; set; }
        public string ErrorCode { get; set; }
        public string AssuranceSerials { get; set; }
        public string UsedCosts { get; set; }
        public string MetaData { get; set; }
        public string Location { get; set; }
    }
}