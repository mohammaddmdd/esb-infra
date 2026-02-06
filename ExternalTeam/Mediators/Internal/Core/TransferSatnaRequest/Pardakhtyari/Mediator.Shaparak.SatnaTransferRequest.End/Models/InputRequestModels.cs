namespace Mediator.Shaparak.SatnaTransferRequest.End.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public string Amount { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationDepNum { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionId { get; set; }

        public string UserReferenceNumber { get; set; }

        public string TrackingNumber { get; set; }
    }
}
