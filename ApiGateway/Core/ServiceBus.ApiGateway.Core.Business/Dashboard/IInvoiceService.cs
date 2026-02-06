using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IInvoiceService
    {
        Task<List<InvoiceItemModel>> GetInvoiceItemsAsync(int clientId, DateTime fromDate, DateTime toDate);
        Task<List<Invoice>> GetInvoicesAsync(int? clientId);
        Task<Invoice> CreateInvoiceAsync(int clientId, DateTime fromDate, DateTime toDate, float discount, int AgreedCost);
        Task<InvoiceModel> GetInvoiceByIdAsync(int invoiceId);
        Task SetInvoiceState(int invoiceId, InvoiceState state);
    }
}
