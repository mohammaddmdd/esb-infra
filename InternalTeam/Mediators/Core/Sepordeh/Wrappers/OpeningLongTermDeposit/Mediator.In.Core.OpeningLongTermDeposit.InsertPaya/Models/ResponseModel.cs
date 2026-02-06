namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models
{
    public class PayaResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public long? Amount { get; set; }
        public string RecieverFullName { get; set; }
        public string DestinationIban { get; set; }
        public string Description { get; set; }
        public string TransactionId { get; set; }
    }
}