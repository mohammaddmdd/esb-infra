namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services.Commands.Queue
{
    public class TransactionToReverse
    {
        public MessageBody MessageBody { get; set; }
        public string RequestId { get; set; }
        public string Token { get; set; }
    }


    public class MessageBody
    {
        public string TransactionId { get; set; }
        public bool ForceReverse { get; set; }
        public bool BtSCall { get; set; } = false;
    }
}
