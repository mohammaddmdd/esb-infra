//using ServiceBus.ApiGateway.Infra.DataContext.EF;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Data.Entity;
//using ServiceBus.ApiGateway.Core.Business.Entities;
//using ServiceBus.ApiGateway.Core.Business.DashboardModels;

//namespace ServiceBus.ApiGateway.Business.Finance
//{
//    public class InvoiceService
//    {
//        private readonly ServiceBusContext serviceBusContext;

//        public InvoiceService(ServiceBusContext serviceBusContext)
//        {
//            this.serviceBusContext = serviceBusContext;
//        }

//        public async Task Get(int clientId, DateTime fromDate, DateTime toDate)
//        {
//            fromDate = fromDate.Date;
//            toDate = toDate.Date.AddDays(1);

//            var requestPrices = serviceBusContext
//                .RequestLogs
//                .Where(x => x.SubscriptionApi.Subscription.ClientId == clientId && x.SendDate >= fromDate && x.SendDate < toDate)
//                .Join(serviceBusContext.SubscriptionApiPrices, x => x.SubscriptionApiId, x => x.SubscriptionApiId, (x, y) => new { Requests = x, Prices = y })
//                .Where(x => x.Requests.SendDate >= x.Prices.FromDate)
//                .GroupBy(x => new { x.Requests.Id, x.Requests.SubscriptionApiId })
//                .Select(x => new { RequestId = x.Key.Id, SubscriptionApiId = x.Key.SubscriptionApiId, PriceFromDate = x.Max(z => z.Prices.FromDate) });

//            var records = await serviceBusContext
//                .SubscriptionApiPrices
//                .Join(requestPrices, x => new Pair { SubscriptionApiId = x.SubscriptionApiId, PriceFromDate = x.FromDate }, x => new Pair { SubscriptionApiId = x.SubscriptionApiId, PriceFromDate = x.PriceFromDate }, (x, y) => new { Price = x, Request = y })
//                .GroupBy(x => new { x.Request.SubscriptionApiId, x.Price.FromDate, x.Price.Price })
//                .Select(x => new { x.Key.SubscriptionApiId, x.Key.FromDate, x.Key.Price, Count = x.Count() })
//                .ToListAsync();

//            records
//                .GroupBy(x => x.SubscriptionApiId, x => new PriceCount { FromDate = x.FromDate, Count = x.Count, Price = x.Price })
//                .Select(x => new InvoiceItemModel { SubscriptionApiId = x.Key, Prices = GeneratePrices(x, fromDate, toDate) });

//        }

//        private List<InvoiceItemPricesModel> GeneratePrices(IEnumerable<PriceCount> prices, DateTime fromDate, DateTime toDate)
//        {
//            List<InvoiceItemPricesModel> list = new List<InvoiceItemPricesModel>();

//            List<PriceCount> priceList = prices.ToList();

//            for (int i = 0; i < priceList.Count; i++)
//            {
//                InvoiceItemPricesModel invoiceItemPrices = new InvoiceItemPricesModel();

//                //priceList.Count = priceList.Count


//            }

//            prices
//                .OrderBy(x => x.FromDate);

//            return null;
//        }

//        public async Task Issue(int clientId, DateTime fromDate, DateTime toDate)
//        {
//            fromDate = fromDate.Date;
//            toDate = toDate.Date.AddDays(1);

//            var requestPrices = serviceBusContext
//                .RequestLogs
//                .Where(x => x.SubscriptionApi.Subscription.ClientId == clientId && x.SendDate >= fromDate && x.SendDate < toDate)
//                .Join(serviceBusContext.SubscriptionApiPrices, x => x.SubscriptionApiId, x => x.SubscriptionApiId, (x, y) => new { Requests = x, Prices = y })
//                .Where(x => x.Requests.SendDate >= x.Prices.FromDate)
//                .GroupBy(x => new { x.Requests.Id, x.Requests.SubscriptionApiId })
//                .Select(x => new { RequestId = x.Key.Id, SubscriptionApiId = x.Key.SubscriptionApiId, PriceFromDate = x.Max(z => z.Prices.FromDate) });

//            var list = await serviceBusContext
//                .SubscriptionApiPrices
//                .Join(requestPrices, x => new Pair { SubscriptionApiId = x.SubscriptionApiId, PriceFromDate = x.FromDate }, x => new Pair { SubscriptionApiId = x.SubscriptionApiId, PriceFromDate = x.PriceFromDate }, (x, y) => new { Price = x, Request = y })
//                .GroupBy(x => new { x.Request.SubscriptionApiId, x.Price.FromDate, x.Price.Price })
//                .Select(x => new { x.Key.SubscriptionApiId, x.Key.FromDate, x.Key.Price, Count = x.Count() })
//                .ToListAsync();
//        }

//        public void Gnet(int subscriptionApiId, DateTime priceDate)
//        {
//            SubscriptionApiPrice price = serviceBusContext
//                .SubscriptionApiPrices
//                .Where(prices => prices.SubscriptionApiId == subscriptionApiId && prices.FromDate <= priceDate)
//                .OrderByDescending(prices => prices.FromDate)
//                .FirstOrDefault();
//        }

//        private class Pair
//        {
//            public int SubscriptionApiId { get; set; }
//            public DateTime PriceFromDate { get; set; }
//        }

//        private class PriceCount
//        {
//            public int Price { get; set; }
//            public int Count { get; set; }
//            public DateTime FromDate { get; set; }
//        }
//    }
//}