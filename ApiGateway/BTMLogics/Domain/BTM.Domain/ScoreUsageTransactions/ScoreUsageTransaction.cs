using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.ScoreUsageTransactions
{
    public class ScoreUsageTransaction : BaseTransactionModel
    {
        public string TransactionCode { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string DepositNumber { get; set; }

        public string FileNumber { get; set; }

        public decimal Score { get; set; }

        public string ErrorCode { get; set; }
    }
}