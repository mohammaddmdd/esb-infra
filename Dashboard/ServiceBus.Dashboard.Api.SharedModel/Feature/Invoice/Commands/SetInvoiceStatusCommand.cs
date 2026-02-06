using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Commands
{
    public class SetInvoiceStateCommand
    {
        public InvoiceState State { get; set; }
    }
}
