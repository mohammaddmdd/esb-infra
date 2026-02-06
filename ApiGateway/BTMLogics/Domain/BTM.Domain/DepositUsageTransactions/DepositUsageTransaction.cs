using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;

namespace BTM.Domain.DepositUsageTransactions
{
    public class DepositUsageTransaction : BaseTransactionModel
    {
        #region InputRequest

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string DepositNumber { get; set; }

        public string FileNumber { get; set; }

        public decimal? UsedAmount { get; set; }

        public string BranchCode { get; set; }

        public decimal? Rate { get; set; }

        public decimal? RemainingAmount { get; set; }

        public decimal? UsedAverageAmount { get; set; }

        public decimal? Amount { get; set; }

        public string ReturnTerm { get; set; }

        public decimal? StandardRate { get; set; }

        public string ScoreStorageType { get; set; }

        public decimal? RemainingWithRate { get; set; }

        #endregion

        #region Response

        public string TransactionCode { get; set; }

        #endregion

        public string ErrorCode { get; set; }
    }
}