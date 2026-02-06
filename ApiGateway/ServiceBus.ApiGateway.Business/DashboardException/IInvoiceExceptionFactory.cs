using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IInvoiceExceptionFactory
    {
        EntityException InvoiceExists(int clientId, DateTime fromDate, DateTime toDate);
        Exception InvoiceNotFound(int invoiceId);
    }
}