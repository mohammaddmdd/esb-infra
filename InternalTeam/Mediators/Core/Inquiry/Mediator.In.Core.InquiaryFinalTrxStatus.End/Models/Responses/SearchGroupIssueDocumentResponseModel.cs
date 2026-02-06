using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses
{
    public class SearchGroupIssueDocumentResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultDataIssueDocument ResultData { get; set; }
    }

    public class ResultDataIssueDocument
    {
        public List<ResultSearchGroupIssueDocument> ResultData { get; set; }
    }

    public class ResultSearchGroupIssueDocument
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
    }
}
