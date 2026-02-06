namespace BTM.ApplicationService.Temp.DomainModels.IssueInterestDocument
{
    public class DomainIssueInterestDocumentTransaction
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

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string EndPointAddress { get; set; }
    }
}