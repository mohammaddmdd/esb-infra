namespace Mediator.Shaparak.PayaTransferRequest.End.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public string Amount { get; set; }

        public string RecieverFullNam { get; set; }

        public string DestinationIban { get; set; }

        public string Description { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionId { get; set; }

        public string EndToEndId { get; set; }

        public string TrackingNumber { get; set; }        
    }
}
