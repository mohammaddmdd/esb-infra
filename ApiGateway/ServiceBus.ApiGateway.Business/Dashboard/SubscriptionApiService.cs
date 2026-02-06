using AutoMapper;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class SubscriptionApiService : ISubscriptionApiService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly ISubscriptionExceptionFactory _exceptionFactory;
        private readonly IClientService clientService;
        private readonly IClientInfoServiceMappingService clientInfoServiceMappingService;
        private readonly IModuleApiService moduleApiService;
        private readonly ISubscriptionService subscriptionService;

        public SubscriptionApiService(BaseContext context, IDashboardCacheService cacheService, IMapper mapper,
            ISubscriptionExceptionFactory exceptionFactory,
            IClientService clientService,
            IClientInfoServiceMappingService clientInfoServiceMappingService,
            IModuleApiService moduleApiService,
            ISubscriptionService subscriptionService
            )
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            this._exceptionFactory = exceptionFactory;
            this.clientService = clientService;
            this.clientInfoServiceMappingService = clientInfoServiceMappingService;
            this.moduleApiService = moduleApiService;
            this.subscriptionService = subscriptionService;

        }

        public async Task<SubscriptionApiMasterInfoModel> GetSubscriptionApiMasterInfoAsync(int subscriptionApiId)
        {
            SubscriptionApiMasterInfoModel subscriptionApiMasterInfoModel = await context.SubscriptionApis
                .Where(s => s.Id == subscriptionApiId)
                .Select(x => new SubscriptionApiMasterInfoModel
                {
                    ClientId = x.Subscription.ClientId,
                    ClientName = x.Subscription.Client.Name,
                    CustomerId = x.Subscription.Client.CustomerId,
                    CustomerName = x.Subscription.Client.Customer.Name,
                    ModuleId = x.ModuleApi.ModuleId,
                    ModuleName = x.ModuleApi.Module.Name,
                    ModuleApiId = x.ModuleApiId,
                    ModuleApiName = x.ModuleApi.ApiName,
                    ModuleApiPath = x.ModuleApi.ApiUrl
                }).FirstOrDefaultAsync();

            if (subscriptionApiMasterInfoModel == null)
            {
                throw _exceptionFactory.SubscriptionApiNotFound(subscriptionApiId);
            }

            return subscriptionApiMasterInfoModel;
        }

        public async Task<SubscriptionApi> GetSubscriptionApiAsync(int subscriptionApiId)
        {
            SubscriptionApi subscriptionApi = await context
                .SubscriptionApis
                .Where(s => s.Id == subscriptionApiId)
                .FirstOrDefaultAsync();

            if (subscriptionApi == null)
            {
                throw _exceptionFactory.SubscriptionApiNotFound(subscriptionApiId);
            }

            return subscriptionApi;
        }

        public Task<List<SubscriptionApiModel>> GetSubscriptionApisAsync(int? subscriptionId)
        {
            IQueryable<SubscriptionApi> query = context.SubscriptionApis.Include(s => s.ModuleApi);
            if (subscriptionId.HasValue)
                query = query.Where(s => s.SubscriptionId == subscriptionId);

            DateTime now = DateTime.Now;

            return query
                .Select(x => new SubscriptionApiModel
                {
                    Id = x.Id,
                    IsEnabled = x.IsActive,
                    MethodType = x.ModuleApi.MethodType,
                    Name = x.ModuleApi.ApiName,
                    OperationId = x.ModuleApi.OperationId,
                    Path = x.ModuleApi.ApiUrl,
                    CurrentPrice = x.Prices.Where(price => price.FromDate < now).OrderByDescending(price => price.FromDate).Select(price => price.Price).FirstOrDefault()
                })
                .ToListAsync();
        }

        public Task<SubscriptionApi> GetSubscriptionApiById(int subscriptionApiId)
        {
            return context.SubscriptionApis.FirstOrDefaultAsync(f => f.Id == subscriptionApiId);
        }

        public async Task<List<SubscriptionApiRule>> GetSubscriptionApiRulesAsync(int subscriptionApiId)
        {
            return await context.SubscriptionApiRules.Where(s => s.SubscriptionApiId == subscriptionApiId).ToListAsync();
        }

        public async Task UpdateSubscriptionApiRulesAsync(int subscriptionApiId, List<SubscriptionApiRuleUpdateModel> subscriptionApiRuleUpdateModels)
        {
            SubscriptionApi subscriptionApi = await context.SubscriptionApis.Where(s => s.Id == subscriptionApiId).Include(s => s.Subscription).FirstOrDefaultAsync();
            if (subscriptionApi == null)
                throw _exceptionFactory.SubscriptionApiNotFound(subscriptionApiId);

            var checkDuplicateResult = subscriptionApiRuleUpdateModels.GroupBy(s => s.PeriodType).Select(group => new
            {
                PeriodType = group.Key,
                Count = group.Count()
            });
            var duplicateItem = checkDuplicateResult.Where(d => d.Count > 1).FirstOrDefault();
            if (duplicateItem != null)
                throw _exceptionFactory.DuplicatePeriodType(duplicateItem.PeriodType);

            int[] changedIds = subscriptionApiRuleUpdateModels.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<SubscriptionApiRule> toBeModifiedSubscriptionApiRules =
                await context.SubscriptionApiRules.Where(c => c.SubscriptionApiId == subscriptionApiId).ToListAsync();
            int wrongId = changedIds.Where(i => !toBeModifiedSubscriptionApiRules.Select(a => a.Id).Contains(i)).FirstOrDefault();
            if (wrongId > 0)
                throw _exceptionFactory.RecordNotBelongToSubscriptionApi(wrongId, subscriptionApiId, typeof(SoapModuleApiReplaceItem));

            IEnumerable<SubscriptionApiRuleUpdateModel> addedSubscriptionApiRules =
                subscriptionApiRuleUpdateModels.Where(c => c.EntityStatus == EntityStatus.Added);
            SubscriptionApiRule subscriptionApiRule = null;
            foreach (var item in addedSubscriptionApiRules)
            {
                if (toBeModifiedSubscriptionApiRules.Any(s => s.PeriodType == item.PeriodType))
                    throw _exceptionFactory.DuplicatePeriodType(item.PeriodType);
               
                subscriptionApiRule = mapper.Map<SubscriptionApiRule>(item);
                subscriptionApiRule.SubscriptionApiId = subscriptionApiId;
                context.SubscriptionApiRules.Add(subscriptionApiRule);
            }

            IEnumerable<SubscriptionApiRuleUpdateModel> modifiedSubscriptionApiRules =
                subscriptionApiRuleUpdateModels.Where(s => s.EntityStatus == EntityStatus.Modified);
            SubscriptionApiRule toBeModifiedSubscriptionApiRule = null;
            foreach (var item in modifiedSubscriptionApiRules)
            {
                if (toBeModifiedSubscriptionApiRules.Any(s => s.PeriodType == item.PeriodType && s.Id != item.Id))
                    throw _exceptionFactory.DuplicatePeriodType(item.PeriodType);
                
                toBeModifiedSubscriptionApiRule = toBeModifiedSubscriptionApiRules.Find(s => s.Id == item.Id);
                toBeModifiedSubscriptionApiRule.CallsCount = item.CallsCount;
                toBeModifiedSubscriptionApiRule.PeriodType = item.PeriodType;
            }

            List<RulePeriodType> rulePeriodTypes = new List<RulePeriodType>();

            IEnumerable<SubscriptionApiRuleUpdateModel> deletedSubscriptionApiRules =
                subscriptionApiRuleUpdateModels.Where(s => s.EntityStatus == EntityStatus.Deleted);

            SubscriptionApiRule toBeDeletedSubscriptionApiRule = null;
            foreach (var item in deletedSubscriptionApiRules)
            {
                toBeDeletedSubscriptionApiRule = toBeModifiedSubscriptionApiRules.Find(s => s.Id == item.Id);
                context.SubscriptionApiRules.Remove(toBeDeletedSubscriptionApiRule);
                rulePeriodTypes.Add(item.PeriodType);
            }

            try
            {
                await context.SaveChangesAsync(true);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                await cacheService.RemoveSubscriptionPerApiAsync(subscriptionApi.Subscription.ModuleId, subscriptionApi.ModuleApiId, subscriptionApi.Subscription.ClientId);
                //await cacheService.RemoveSubscriptionAsync(subscriptionApi.Subscription.ModuleId, subscriptionApi.Subscription.ClientId);
                if (rulePeriodTypes.Count > 0)
                    await cacheService.RemoveSubscriptionApiRulesAsync(subscriptionApi.Id, rulePeriodTypes);
            }
         
        }

        public async Task SubscriptionApiRulesByDefault(int clientId, List<string> clientInfoServiceIdList)
        {
            await clientService.GetClientByIdAsync(clientId);
            foreach (var item in clientInfoServiceIdList)
            {
                await SubscriptionApiRulesByDefault(clientId, item);
            }

        }

        public async Task SubscriptionApiRulesByDefault(int clientId, string clientInfoServiceId)
        {
            var clientInfoService = await clientInfoServiceMappingService.GetClientInfoServiceMappingByClientInfoServiceIdAsync(clientInfoServiceId);
            if (clientInfoService == null)
            {
                return;
            }


            var moduleApi = await moduleApiService.GetModuleApi(clientInfoService.EsbApiId.ToSafeInt());
            if (moduleApi == null)
            {
                return;
            }

            var subscription = (await subscriptionService.GetSubscriptionListAsync(clientId)).
                FirstOrDefault(s => s.ModuleId == moduleApi.ModuleId);
            if (subscription == null)
            {
                subscription = await subscriptionService.CreateSubscriptionAsync(moduleApi.ModuleId, clientId, true);
            }
            var subscriptionApi = await context.SubscriptionApis.
                FirstOrDefaultAsync(s => s.ModuleApiId == moduleApi.Id && s.SubscriptionId == subscription.Id);
            if (subscriptionApi == null)
            {
                subscriptionApi = new SubscriptionApi()
                {
                    SubscriptionId = subscription.Id,
                    IsActive = true,
                    ModuleApiId = moduleApi.Id,
                };

                context.SubscriptionApis.Add(subscriptionApi);
                var resultSubscriptionApis = await context.SaveChangesAsync(true) > 0;
                if (!resultSubscriptionApis)
                    return;
            }

            var subscriptionApiRule = await context.SubscriptionApiRules.
                FirstOrDefaultAsync(s => s.SubscriptionApiId == subscriptionApi.Id);
            if (subscriptionApiRule == null)
            {
                subscriptionApiRule = new SubscriptionApiRule()
                {
                    SubscriptionApiId = subscriptionApi.Id,
                    PeriodType = Core.Business.Enums.RulePeriodType.Daily,
                    CallsCount = null
                };
                context.SubscriptionApiRules.Add(subscriptionApiRule);
                await context.SaveChangesAsync(true);
            }

        }

        public async Task<bool> ClearSubscriptionApiCacheById(int subApiId)
        {
            var subscriptionApi = await context.SubscriptionApis.Include(i => i.Subscription)
                .FirstOrDefaultAsync(f => f.Id == subApiId);

            if (subscriptionApi != null)
                await cacheService.RemoveSubscriptionPerApiAsync(subscriptionApi.Subscription.ModuleId, subscriptionApi.ModuleApiId, subscriptionApi.Subscription.ClientId);

            return true;
        }
    }
}
