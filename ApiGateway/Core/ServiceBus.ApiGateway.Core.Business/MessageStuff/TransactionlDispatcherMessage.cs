using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.MessageStuff
{
    public class TransactionalDispatcherMessage<T> : DispatcherMessage where T : class
    {
        //public Transaction<T> Transaction { get; set; }

        //public bool IsTransactional()
        //{
        //    return Transaction != null;
        //}
    }
}
