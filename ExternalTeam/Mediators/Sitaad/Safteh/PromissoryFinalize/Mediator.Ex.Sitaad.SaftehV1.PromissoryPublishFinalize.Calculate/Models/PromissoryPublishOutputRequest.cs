
namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculate.Models
{
    public class PromissoryPublishOutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public long PaymentId { get; set; }

        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }

        public string PromissoryId { get; set; }

        public string UnSignedPdf { get; set; }

        public string SatnaTransactionId { get; set; }
       
    }
}
