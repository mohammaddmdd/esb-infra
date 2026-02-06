using ServiceBus.QueueProvider.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface ITransactionSynchronization
    {
        void Suspend();
        void Resume();
        void BeforeCommit(bool readOnly);
        void AfterCommit();
        void BeforeCompletion();
        void AfterCompletion(TransactionSynchronizationStatus status);
    }
}
