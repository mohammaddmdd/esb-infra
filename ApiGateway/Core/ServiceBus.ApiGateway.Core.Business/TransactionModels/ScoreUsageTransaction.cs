using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class ScoreUsageTransaction : TransactionObject
    {
        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public string TransactionCode { get; set; }

        public int RsCode { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string DepositNumber { get; set; }

        public string FileNumber { get; set; }

        public decimal Score { get; set; }

        public string InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }
    }
}