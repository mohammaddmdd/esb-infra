using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.QueueProvider.Enums
{
    public enum TransactionSynchronizationStatus
    {
        Committed,
        Rolledback,
        Unknown
    }  
}
