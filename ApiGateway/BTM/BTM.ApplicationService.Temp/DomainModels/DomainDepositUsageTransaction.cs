using System;

namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainDepositUsageTransaction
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

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string EndPointAddress { get; set; }
    }
}