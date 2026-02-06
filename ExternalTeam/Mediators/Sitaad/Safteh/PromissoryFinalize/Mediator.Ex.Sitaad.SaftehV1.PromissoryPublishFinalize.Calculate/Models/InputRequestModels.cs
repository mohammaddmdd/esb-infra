namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public long? Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationDepNum { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
    }
}
