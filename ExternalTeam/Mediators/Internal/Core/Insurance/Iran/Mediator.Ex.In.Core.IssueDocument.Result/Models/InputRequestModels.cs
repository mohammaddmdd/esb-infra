using Mediator.Ex.In.Core.IssueDocument.Result.Models.SubModels;

namespace Mediator.Ex.In.Core.IssueDocument.Result.Models
{
    public class MainInputRequest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
    }
    public class InputRequest
    {
        public string ControlCode { get; set; }

        public string AccountNumber { get; set; }

        public string Rrn { get; set; }

        public string GatewayTypeCode { get; set; }
    }
    public class IssueDocumentInputRequest : MainInputRequest
    {
        public string Transactiondate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionCode { get; set; }

        public string DocumentNumber { get; set; }
    }
    public class InstallmentInquiryInputRequest : MainInputRequest
    {
        public ResultData ResultData { get; set; }
    }
}
