using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum InvoiceState : byte
    {
        WaitingForPayment = 1,
        Paid=2,
        Cancel=3
    }
}
