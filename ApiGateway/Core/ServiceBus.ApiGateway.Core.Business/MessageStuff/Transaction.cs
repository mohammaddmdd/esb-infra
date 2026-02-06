using System;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.MessageStuff
{
    public interface ITransactionObject { }

    [Serializable]
    public class TransactionObject : ITransactionObject
    {

    }

    public interface ITransaction<out T> { }


    [Serializable]
    public class Transaction
    {
        public Guid TransactionId { get; set; }
        public int ClientId { get; set; }
        public ITransactionObject TransactionObject { get; set; }
        public TransactionState State { get; set; }
    }


    [Serializable]
    public class Transaction<T> : Transaction, ITransaction<T> where T : ITransactionObject, new()
    {
        public Transaction(Guid transactionId, int clientId, T transactionObject)
        {
            TransactionId = transactionId;
            ClientId = clientId;
            TransactionObject = transactionObject;
            State = TransactionState.Initial;
        }
    }
}
