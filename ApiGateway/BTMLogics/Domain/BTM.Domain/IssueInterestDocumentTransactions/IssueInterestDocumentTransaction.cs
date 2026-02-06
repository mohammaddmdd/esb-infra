using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.IssueInterestDocumentTransactions
{
    public class IssueInterestDocumentTransaction : BaseTransactionModel
    {
        #region InputRequest

        public decimal? Amount { get; set; }

        public string SourceDepositNumber { get; set; }

        public string DestinationDepositNumber { get; set; }

        public string IssueInterestTransactionType { get; set; }

        public string DetailType { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string ErrorCode { get; set; }
    }
}