namespace Mediator.In.Core.WithdrawIssue.End.Models
{
    public class ResultDataModel
    {
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }

        public static ResultDataModel Create(IssueDocumentResponseModel responseModel)
        {
            return new ResultDataModel
            {
                TransactionNumber = responseModel.TransactionCode,
                DocNumber = responseModel.DocumentNumber
            };
        }
    }
}
