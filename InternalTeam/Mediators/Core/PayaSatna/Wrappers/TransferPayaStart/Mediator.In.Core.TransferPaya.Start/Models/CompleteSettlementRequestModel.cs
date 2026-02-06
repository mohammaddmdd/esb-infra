namespace Mediator.In.Core.TransferPaya.Start.Models
{
    public class CompleteSettlementRequestModel
    {
        public string UserId { get; set; }
        public long Amount { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PaymentId { get; set; } 
        public string Description { get; set; }
        public bool AutoVerify { get; set; }
        public string ReturnDepositNumber { get; set; }
        public string DestinationToolId { get; set; }
        public string SourceIban { get; set; }
        public string SourceDepositNumber { get; set; }
        public string ToolCode { get; set; }
        public string Currency { get; set; }
        public string TransactionId { get; set; }
        public string PodToken { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        //public string ToolId { get; set; }
        public string ProductTypeCode { get; set; }
        public string DetailType { get; set; }
    }
}
