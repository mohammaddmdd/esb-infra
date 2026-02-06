namespace Mediator.In.Core.UnblockAmountAndIssueDoc.End.Models
{
    public class ResultDataModel
    {
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }

        public static ResultDataModel Create(ResultDataModelIssueDocument resultDataModelIssueDocument
            , ResultDataModelUnblockDepositeAmount resultDataModelUnblockDepositeAmount)
        {
            if (resultDataModelIssueDocument == null || resultDataModelUnblockDepositeAmount ==null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionId = resultDataModelIssueDocument.TransactionId,
                TransactionDate = resultDataModelIssueDocument.TransactionDate,
                TransactionCode = resultDataModelIssueDocument.TransactionCode,
                DocumentNumber = resultDataModelIssueDocument.DocumentNumber
            };
        }
    }

    public class ResultDataModelUnblockDepositeAmount
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string TransactionDate { get; set; }
       
    }
    public class ResultDataModelIssueDocument
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
       
    }
}
