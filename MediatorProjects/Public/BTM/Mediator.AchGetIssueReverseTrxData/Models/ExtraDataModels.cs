
namespace Mediator.AchGetIssueReverseTrxData.Models
{
    public class ExtraDataRequest
    {
        public string TransactionNumber { get; set; }

        public string DocumentNumber { get; set; }

        public string TransactionId { get; set; }

        public static ExtraDataRequest CreateByDocNum(string documentNumber)
        {
            return new ExtraDataRequest { DocumentNumber = documentNumber };
        }

        public static ExtraDataRequest CreateByTrxNum(string transactionCode)
        {
            return new ExtraDataRequest { TransactionNumber = transactionCode };
        }
    }
}
