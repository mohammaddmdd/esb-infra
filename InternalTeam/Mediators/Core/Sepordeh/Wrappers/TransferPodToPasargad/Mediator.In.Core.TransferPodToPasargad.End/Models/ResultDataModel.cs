namespace Mediator.In.Core.TransferPodToPasargad.End.Models
{
    public class ResultData
    {

        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public string ReferenceNumber { get; set; }


        public static ResultData Create(ResultPodTransfer podResultData, ResultIssueDocument resultIssue)
        {
            return new ResultData()
            {
                ReferenceNumber = podResultData.ResultData.ReferenceNumber,
                DocumentNumber = resultIssue.DocumentNumber,
                TransactionCode = resultIssue.TransactionCode,
                TransactionDate = resultIssue.Transactiondate,
                TransactionId = resultIssue.TransactionId
            };
        }



    }

}
