using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class InvoiceExceptionFactory : IInvoiceExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public InvoiceExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException InvoiceExists(int clientId, DateTime fromDate, DateTime toDate)
        {
            return new EntityException($"Invoice exists for client ({clientId}) from {fromDate} to {toDate}", _stringLocalizer["InvoiceExists"], typeof(Invoice));
        }

        public Exception InvoiceNotFound(int invoiceId)
        {
            return new EntityNotFoundException(typeof(Invoice), invoiceId.ToString());
        }
    }
}