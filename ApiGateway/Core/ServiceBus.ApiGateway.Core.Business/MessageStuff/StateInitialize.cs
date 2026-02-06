using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.MessageStuff
{
    public class StateInitialize : ITransactionState
    {
        public ITransactionState Initialize()
        {
            return new StateInitialize();
        }
    }
}
