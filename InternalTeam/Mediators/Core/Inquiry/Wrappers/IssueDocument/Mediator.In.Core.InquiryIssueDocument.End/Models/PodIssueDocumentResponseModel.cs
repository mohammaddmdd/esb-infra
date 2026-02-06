namespace Mediator.In.Core.InquiryIssueDocument.End.Models
{
    public class CompleteSettlementResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<PodIssueDocumentResponseModel> ResultData { get; set; }
    }
    public class PodIssueDocumentResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public PodResultData ResultData { get; set; }
    }

    public class PodResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<PodResult> Result { get; set; }

    }

    public class PodResult
    {
        public decimal? Amount { get; set; }

        public string Status { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string ReferenceId { get; set; }

        public string Description { get; set; }

        public string SendToBankDate { get; set; }

        public string CancelDate { get; set; }

        public string DoneDate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationToolId { get; set; }

        public long? SettlementId { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public long? DocumentItemId { get; set; }

        public string ReturnDepositNumber { get; set; }

    }
}
