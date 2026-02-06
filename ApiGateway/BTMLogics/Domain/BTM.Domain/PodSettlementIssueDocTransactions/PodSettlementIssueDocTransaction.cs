using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.PodSettlementIssueDocTransactions
{
    public class PodSettlementIssueDocTransaction : BaseTransactionModel
    {

        #region InputRequest

        public string UserId { get; set; }

        public string SourceToolId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string DestinationToolId { get; set; }

        public string PaymentId { get; set; }

        public string OriginalTransactionId { get; set; }

        public string EndToEndId { get; set; }

        public string DetailType { get; set; }

        public string PodSettlementType { get; set; }

        public string Token { get; set; }

        public string GuildCode { get; set; }


        #endregion

        #region Response

        public long? SettlementId { get; set; }

        public string ReferenceNumber { get; set; }

        public string SettlementStatus { get; set; }

        public DateTime? DoneDate { get; set; }

        #endregion

        public string InsertType { get; set; }

        public string ErrorCode { get; set; }
    }
}
