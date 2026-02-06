using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.WalletTransactions
{
    public class WalletTransaction : BaseTransactionModel
    {
        public string RequestNo { get; set; }

        public string HostKey { get; set; }

        public string WalletAccountNumber { get; set; }        

        public string TargetWalletAccountNo { get; set; }

        public string Amount { get; set; }

        public string Description { get; set; }        

        public string ErrorCode { get; set; }
    }
}
