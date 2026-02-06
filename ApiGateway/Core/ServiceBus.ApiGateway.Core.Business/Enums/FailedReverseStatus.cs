using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum FailedReverseStatus
    {
        TrxNotFound = 0,
        SubTrxNotFound=1,
        IrreversibleTrx=2,
        VerifiedTrx=3,
        MaxTry =4
    }
}
