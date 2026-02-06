using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CompleteSettlementTransactions
{
    public class CompleteSettlementTransaction : BaseTransactionModel
    {
        #region InputRequest

        public string UserId { get; set; }

        public string SourceToolId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string DestinationToolId { get; set; }

        public string PaymentId { get; set; }

        public string BranchCode { get; set; }

        public string SettlementType { get; set; }

        public string DetailType { get; set; }

        #endregion

        #region Response

        public long? SettlementId { get; set; }

        public string ReferenceNumber { get; set; }

        public string SettlementStatus { get; set; }

        public DateTime? DoneDate { get; set; }

        #endregion

        public string ErrorCode { get; set; }
    }
}