using AutoMapper;
using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class SubscriptionApiPriceService : ISubscriptionApiPriceService
    {
        private readonly BaseContext _context;
        private readonly ISubscriptionExceptionFactory _exceptionFactory;
        private readonly IStringLocalizer _stringLocalizer;
        private readonly IMapper _mapper;

        public SubscriptionApiPriceService(BaseContext context, ISubscriptionExceptionFactory exceptionFactory, IMapper mapper)
        {
            _context = context;
            _exceptionFactory = exceptionFactory;
            _mapper = mapper;
        }
        public async Task<SubscriptionApiPrice> CreateSubscriptionApiPriceAsync(SubscriptionApiPriceAddModel subApiPriceAddModel)
        {
            if (await CheckActiveInvoice(subApiPriceAddModel.SubscriptionApiId, subApiPriceAddModel.FromDate))
            {
                throw _exceptionFactory.UnableToChangeSubApiPrice(subApiPriceAddModel.SubscriptionApiId, subApiPriceAddModel.FromDate);
            }

            bool isExistDateTime = await _context.SubscriptionApiPrices.AnyAsync(
                s => s.SubscriptionApiId == subApiPriceAddModel.SubscriptionApiId
                && s.FromDate == subApiPriceAddModel.FromDate);
            if (isExistDateTime)
            {
                throw _exceptionFactory.DuplicatePriceDate(subApiPriceAddModel.FromDate);
            }

            var subApiPrice = new SubscriptionApiPrice
            {
                FromDate = subApiPriceAddModel.FromDate,
                Price = subApiPriceAddModel.Price,
                SubscriptionApiId = subApiPriceAddModel.SubscriptionApiId
            };

            _context.SubscriptionApiPrices.Add(subApiPrice);
            await _context.SaveChangesAsync(true);

            return subApiPrice;
        }

        public async Task DeleteSubscriptionApiPriceAsync(int subApiPriceId)
        {
            SubscriptionApiPrice subApiPrice = await _context.SubscriptionApiPrices.FirstOrDefaultAsync(c => c.Id == subApiPriceId);
            if (subApiPrice == null)
            {
                throw _exceptionFactory.SubscriptionApiPriceNotFound(subApiPriceId);
            }

            if (await CheckActiveInvoice(subApiPrice.SubscriptionApiId, subApiPrice.FromDate))
            {
                throw new EntityException(
                    $"There is Active Invoice for SubscriptionApiId:{subApiPrice.SubscriptionApiId} and FromDate:{subApiPrice.FromDate}",
                    _stringLocalizer["UnableToChangeSubApiPrice"],
                    typeof(SubscriptionApiPrice));
            }

            _context.SubscriptionApiPrices.Remove(subApiPrice);
            await _context.SaveChangesAsync(true);
        }

        public async Task<SubscriptionApiPrice> GetSubscriptionApiPriceByIdAsync(int subscriptionApiPriceId)
        {
            SubscriptionApiPrice subApiPrice = await _context.SubscriptionApiPrices.FirstOrDefaultAsync(c => c.Id == subscriptionApiPriceId);
            if (subApiPrice == null)
            {
                throw _exceptionFactory.SubscriptionApiPriceNotFound(subscriptionApiPriceId);
            }

            return subApiPrice;
        }

        public Task<List<SubscriptionApiPrice>> GetSubscriptionApiPricesAsync(int? subscriptionApiId)
        {
            IQueryable<SubscriptionApiPrice> query = _context.SubscriptionApiPrices;
            if (subscriptionApiId.HasValue)
                query = query.Where(s => s.SubscriptionApiId == subscriptionApiId);
            query = query.OrderBy(s => s.FromDate);

            return query.ToListAsync();
        }

        public async Task<SubscriptionApiPrice> UpdateSubscriptionApiPrice(int subApiPriceId, SubscriptionApiPriceUpdateModel subApiPriceUpdateModel)
        {
            SubscriptionApiPrice subApiPrice = await _context.SubscriptionApiPrices.FirstOrDefaultAsync(c => c.Id == subApiPriceId);
            if (subApiPrice == null)
            {
                throw _exceptionFactory.SubscriptionApiPriceNotFound(subApiPriceId);
            }

            bool isExistDateTime = await _context.SubscriptionApiPrices.AnyAsync(
              s => s.SubscriptionApiId == subApiPrice.SubscriptionApiId
              && s.FromDate == subApiPriceUpdateModel.FromDate
              && s.Id != subApiPriceId);
            if (isExistDateTime)
            {
                throw new EntityException(
                    $"Duplicate FromDate:{subApiPriceUpdateModel.FromDate}",
                    _stringLocalizer["DuplicateValue", _stringLocalizer["Date"]],
                    typeof(SubscriptionApiPrice));
            }

            if (await CheckActiveInvoice(subApiPrice.SubscriptionApiId, subApiPrice.FromDate)
                || await CheckActiveInvoice(subApiPrice.SubscriptionApiId, subApiPriceUpdateModel.FromDate))
            {
                throw new EntityException(
                    $"There is Active Invoice for SubscriptionApiId:{subApiPrice.SubscriptionApiId} and FromDate:{subApiPrice.FromDate}",
                    _stringLocalizer["UnableToChangeSubApiPrice"],
                    typeof(SubscriptionApiPrice));
            }

            subApiPrice.FromDate = subApiPriceUpdateModel.FromDate;
            subApiPrice.Price = subApiPriceUpdateModel.Price;

            await _context.SaveChangesAsync(true);
            return subApiPrice;
        }

        private async Task<bool> CheckActiveInvoice(int subscriptionApiId, DateTime fromDate)
        {
            bool result;
            SubscriptionApiPrice subApiPrice = await _context.SubscriptionApiPrices
                .Where(s => s.FromDate > fromDate)
                .OrderBy(s => s.FromDate)
                .FirstOrDefaultAsync();

            if (subApiPrice != null)
            {
                var toDate = subApiPrice.FromDate.AddSeconds(-1);
                result = await _context.InvoiceItems.AnyAsync(i =>
                i.FromDate <= toDate && fromDate <= i.ToDate
                && i.SubscriptionApiId == subscriptionApiId
                && i.Invoice.InvoiceState != Core.Business.Enums.InvoiceState.Cancel);
            }
            else
            {
                result = await _context.InvoiceItems.AnyAsync(i =>
                i.ToDate >= fromDate
                && i.SubscriptionApiId == subscriptionApiId
                && i.Invoice.InvoiceState != Core.Business.Enums.InvoiceState.Cancel);
            }

            return result;
        }
    }
}