namespace Mediator.In.Core.InquiryIssueDocument.End.Models
{
    public class InquiryDepositServicesResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }

        public ResultDataIssueDoc ResultData { get; set; }
    }

    public class ResultDataIssueDoc
    {
        public string TransactionId { get; set; }
        public string ServiceName { get; set; }
        public string TransactionCode { get; set; }
        public string AsyncTrackerId { get; set; }
        public List<IssueDocumentInfoModel> IssueDocumentInfoList { get; set; }
    }

    public class IssueDocumentInfoModel
    {
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public string StatusValue { get; set; }
        public string StatusCode { get; set; }
        public string TransactionId { get; set; }
        public string AsyncTrackerId { get; set; }
        public string TransactionDate { get; set; }
    }
}
