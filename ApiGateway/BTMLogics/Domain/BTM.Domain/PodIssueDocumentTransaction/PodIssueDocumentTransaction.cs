using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.PodIssueDocumentTransaction
{
    public class PodIssueDocumentTransaction : BaseTransactionModel
    {
        #region InputRequest

        public string SourceDepositNumber { get; set; }

        public decimal Amount { get; set; }

        public string WorkingDate { get; set; }

        public int TransactionTypeCodes { get; set; }

        public int? DestTransactionTypeCodes { get; set; }

        public string MerchantBankId { get; set; }

        public string Terminal { get; set; }

        public int? BranchCode { get; set; }

        public string Description { get; set; }

        public string SourceDocumentItemDescription { get; set; }

        public string DestinationDocumentItemDescription { get; set; }

        public string LocalTransactionDate { get; set; }

        public string LocalTransactionTime { get; set; }

        public string CardNumber { get; set; }

        public string DestinationDepositNumber { get; set; }

        public int? IssueDocumentTransactionType { get; set; }


        #endregion

        #region Response
        public string IssuanceDate { get; set; }

        public string CurrencyCode { get; set; }

        public string TransactionNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public string ErrorCode { get; set; }

        #endregion
    }
}
