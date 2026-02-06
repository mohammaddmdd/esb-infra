namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public abstract class TransactionalRequestModel
    {
        public string TransactionId { get; set; }
    }
}
