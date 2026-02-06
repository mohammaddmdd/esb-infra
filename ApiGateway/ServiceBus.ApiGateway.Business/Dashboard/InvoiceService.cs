using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class InvoiceService : IInvoiceService
    {
        private readonly BaseContext _context;
        private readonly IInvoiceExceptionFactory _exceptionFactory;
        private readonly IMapper _mapper;

        public InvoiceService(BaseContext context, IInvoiceExceptionFactory exceptionFactory, IMapper mapper)
        {
            _context = context;
            _exceptionFactory = exceptionFactory;
            _mapper = mapper;
        }

        public Task<List<Invoice>> GetInvoicesAsync(int? clientId)
        {
            IQueryable<Invoice> query = _context.Invoices
                .Include(x => x.Client)
                .Include(x => x.Client.Customer);
            if (clientId.HasValue)
                query = query.Where(q => q.ClientId == clientId);
            return query.ToListAsync();
        }

        public async Task<Invoice> CreateInvoiceAsync(int clientId, DateTime fromDate, DateTime toDate, float discount, int AgreedCost)
        {
            fromDate = fromDate.Date;
            toDate = toDate.Date.AddDays(1).AddSeconds(-1);

            bool invoiceOverlapped = await _context.Invoices.AnyAsync(x => x.ClientId == clientId && x.InvoiceState != Core.Business.Enums.InvoiceState.Cancel && x.FromDate < toDate && fromDate < x.ToDate);
            if (invoiceOverlapped)
            {
                throw _exceptionFactory.InvoiceExists(clientId, fromDate, toDate);
            }

            List<InvoiceItemModel> items = await GetInvoiceItemsAsync(clientId, fromDate, toDate);

            Invoice invoice = new Invoice
            {
                AgreedCost = AgreedCost,
                ToDate = toDate,
                FromDate = fromDate,
                ClientId = clientId,
                DiscountPercentage = discount,
                InvoiceState = Core.Business.Enums.InvoiceState.WaitingForPayment,
                Items = items.SelectMany(GetInvoiceItems).ToList(),
            };
            invoice.TotalCost = invoice.Items.Sum(x => x.Price * x.RequestCount);

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync(true);
            return invoice;


            List<InvoiceItem> GetInvoiceItems(InvoiceItemModel item)
            {
                List<InvoiceItem> list = new List<InvoiceItem>();

                for (int i = 0; i < item.Prices.Count; i++)
                {
                    list.Add(new InvoiceItem
                    {
                        FromDate = item.Prices[i].FromDate,
                        Price = item.Prices[i].Price,
                        RequestCount = item.Prices[i].Count,
                        ToDate = item.Prices[i].ToDate,
                        SubscriptionApiId = item.SubscriptionApiId
                    });
                }

                return list;
            }
        }

        public async Task<List<InvoiceItemModel>> GetInvoiceItemsAsync(int clientId, DateTime fromDate, DateTime toDate)
        {
            fromDate = fromDate.Date;
            toDate = toDate.Date.AddDays(1).AddSeconds(-1);

            var subIds = await _context.Subscriptions.Include(i => i.SubscriptionApis)
                .Where(w => w.ClientId == clientId).SelectMany(s => s.SubscriptionApis.Select(a => a.Id)).ToListAsync();

            var requestPrices = _context
                .RequestLogs
                .Where(x => x.SubscriptionApiId != null && subIds.Contains(x.SubscriptionApiId ?? 0) && x.ResponseDateTime >= fromDate && x.ResponseDateTime <= toDate && (x.IsSuccessStatusCode == true || x.IsSuccessStatusCode == null))
                .Join(_context.SubscriptionApiPrices, x => x.SubscriptionApiId, x => x.SubscriptionApiId, (x, y) => new { Requests = x, Prices = y })
                .Where(x => x.Requests.ResponseDateTime >= x.Prices.FromDate)
                .GroupBy(x => new { x.Requests.Id, x.Requests.SubscriptionApiId })
                .Select(x => new { RequestId = x.Key.Id, SubscriptionApiId = x.Key.SubscriptionApiId ?? 0, PriceFromDate = x.Max(z => z.Prices.FromDate) });


            var records = _context
                           .SubscriptionApiPrices
                           .Where(x => requestPrices.Any(a => a.PriceFromDate == x.FromDate && a.SubscriptionApiId == x.SubscriptionApiId))
                           .GroupJoin(requestPrices,
                               x => new Pair { SubscriptionApiId = x.SubscriptionApiId, PriceFromDate = x.FromDate },
                               x => new Pair { SubscriptionApiId = x.SubscriptionApiId, PriceFromDate = x.PriceFromDate },
                               (x, y) => new { Price = x, Request = y }).ToList();

            List<int> subscriptionApiIds = records.SelectMany(r => r.Request.Select(x => x.SubscriptionApiId)).Distinct().ToList();

            var modules = await _context
                .SubscriptionApis
                .Where(x => subscriptionApiIds.Contains(x.Id))
                .Select(x => new { subscriptionApiId = x.Id, x.ModuleApiId, x.ModuleApi.ApiName, x.ModuleApi.ModuleId, ModuleName = x.ModuleApi.Module.Name })
                .ToListAsync();

            List<InvoiceItemModel> list = records
                .GroupBy(x => x.Price.SubscriptionApiId, x => new PriceCount { FromDate = x.Price.FromDate, Count = x.Request.Count(), Price = x.Price.Price })
                .Join(modules, x => x.Key, x => x.subscriptionApiId, (x, y) => new { x, y })
                .Select(x => new InvoiceItemModel
                {
                    SubscriptionApiId = x.y.subscriptionApiId,
                    ModuleName = x.y.ModuleName,
                    ModuleId = x.y.ModuleId,
                    ModuleApiId = x.y.ModuleApiId,
                    ApiName = x.y.ApiName,
                    Prices = GeneratePrices(x.x, fromDate, toDate)
                })
                .ToList();

            return list;
        }

        private List<InvoiceItemPricesModel> GeneratePrices(IEnumerable<PriceCount> prices, DateTime fromDate, DateTime toDate)
        {
            List<InvoiceItemPricesModel> list = new List<InvoiceItemPricesModel>();

            List<PriceCount> priceList = prices.OrderBy(x => x.FromDate).ToList();

            for (int i = 0; i < priceList.Count; i++)
            {
                if (priceList[i].Count == 0)
                {
                    continue;
                }

                InvoiceItemPricesModel invoiceItemPrices = new InvoiceItemPricesModel();

                invoiceItemPrices.Count = priceList[i].Count;
                invoiceItemPrices.Price = priceList[i].Price;

                if (priceList.Count == 1) // تنها یک قیمت دارد
                {
                    if (priceList[i].FromDate < fromDate)
                    {
                        invoiceItemPrices.FromDate = fromDate;
                    }
                    else
                    {
                        invoiceItemPrices.FromDate = priceList[i].FromDate;
                    }

                    invoiceItemPrices.ToDate = toDate;
                }
                else
                {
                    if (i == 0) //اولین مبلغ باشد و بیش از یک قیمت وجود داشته باشد
                    {
                        if (priceList[i].FromDate < fromDate)
                        {
                            invoiceItemPrices.FromDate = fromDate;
                        }
                        else
                        {
                            invoiceItemPrices.FromDate = priceList[i].FromDate;
                        }

                        invoiceItemPrices.ToDate = priceList[i + 1].FromDate.AddSeconds(-1);
                    }
                    else if (i == priceList.Count - 1) // آخرین قیمت باشد
                    {
                        invoiceItemPrices.FromDate = priceList[i].FromDate;
                        invoiceItemPrices.ToDate = toDate;
                    }
                    else
                    {
                        invoiceItemPrices.FromDate = priceList[i].FromDate;
                        invoiceItemPrices.ToDate = priceList[i + 1].FromDate.AddSeconds(-1);
                    }
                }

                list.Add(invoiceItemPrices);
            }

            return list;
        }

        public async Task<InvoiceModel> GetInvoiceByIdAsync(int invoiceId)
        {
            InvoiceModel invoice = await _context
                .Invoices
                .Include(x => x.Items)
                .Where(x => x.Id == invoiceId)
                .Select(x => new InvoiceModel
                {
                    InvoiceId = x.Id,
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    AgreedCost = x.AgreedCost,
                    Discount = x.DiscountPercentage,
                    ClientId = x.ClientId,
                    ClientName = x.Client.Name,
                    CustomerId = x.Client.CustomerId,
                    CustomerName = x.Client.Customer.Name,
                    State = x.InvoiceState,
                    TotalCost = x.TotalCost,
                    Items = x.Items.GroupBy(item => item.SubscriptionApi)
                    .Select(item => new InvoiceItemModel
                    {
                        ApiName = item.Key.ModuleApi.ApiName,
                        ModuleApiId = item.Key.ModuleApiId,
                        ModuleId = item.Key.ModuleApi.ModuleId,
                        ModuleName = item.Key.ModuleApi.Module.Name,
                        SubscriptionApiId = item.Key.Id,
                        Prices = item.Select(price => new InvoiceItemPricesModel
                        {
                            Count = price.RequestCount,
                            FromDate = price.FromDate,
                            Price = price.Price,
                            ToDate = price.ToDate
                        }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (invoice == null)
            {
                throw _exceptionFactory.InvoiceNotFound(invoiceId);
            };

            return invoice;
        }

        public async Task SetInvoiceState(int invoiceId, InvoiceState state)
        {
            Invoice invoice = await _context
              .Invoices
              .Where(x => x.Id == invoiceId)
              .FirstOrDefaultAsync();

            if (invoice == null)
            {
                throw _exceptionFactory.InvoiceNotFound(invoiceId);
            };

            invoice.InvoiceState = state;

            await _context.SaveChangesAsync(true);
        }

        private class Pair
        {
            public int SubscriptionApiId { get; set; }
            public DateTime PriceFromDate { get; set; }
        }

        private class PriceCount
        {
            public int Price { get; set; }
            public int Count { get; set; }
            public DateTime FromDate { get; set; }
        }
    }
}
