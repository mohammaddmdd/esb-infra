using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class StaticValueService : IStaticValueService
    {
        private readonly BaseContext context;
        private readonly IMapper mapper;
        private readonly IStaticValueExceptionFactory staticValueExceptionFactory;
        private readonly IDashboardCacheService cacheService;
        private readonly ISubscriptionExceptionFactory subscriptionExceptionFactory;
        private readonly IClientExceptionFactory clientExceptionFactory;
        private readonly IModuleExceptionFactory moduleExceptionFactory;
        private readonly IModuleApiExceptionFactory moduleApiExceptionFactory;
        private readonly ILogger<StaticValueService> _logger;

        public StaticValueService(BaseContext context,
            IMapper mapper,
            IDashboardCacheService cacheService,
            IStaticValueExceptionFactory staticValueExceptionFactory,
            ISubscriptionExceptionFactory subscriptionExceptionFactory,
            IClientExceptionFactory clientExceptionFactory,
            IModuleExceptionFactory moduleExceptionFactory,
            IModuleApiExceptionFactory moduleApiExceptionFactory,
            ILogger<StaticValueService> logger
            )
        {
            this.context = context;
            this.mapper = mapper;
            this.cacheService = cacheService;
            this.staticValueExceptionFactory = staticValueExceptionFactory;
            this.subscriptionExceptionFactory = subscriptionExceptionFactory;
            this.clientExceptionFactory = clientExceptionFactory;
            this.moduleExceptionFactory = moduleExceptionFactory;
            this.moduleApiExceptionFactory = moduleApiExceptionFactory;
            _logger = logger;

        }

        public async Task<StaticValue> AddStaticValueAsync(StaticValue staticValue)
        {
            _logger.LogInformation($"Starting AddStaticValueAsync. StaticValue: {staticValue?.ToSafeJson()}");

            try
            {
                int hasValueCount = (staticValue.ClientId.HasValue ? 1 : 0) + (staticValue.ModuleId.HasValue ? 1 : 0) +
                                    (staticValue.ModuleApiId.HasValue ? 1 : 0) + (staticValue.SubscriptionId.HasValue ? 1 : 0);

                if (hasValueCount != 1)
                {
                    _logger.LogWarning($"Invalid StaticValue: exactly one of ClientId, ModuleId, ModuleApiId, or SubscriptionId must have a value. Name={staticValue.Name}, HasValueCount={hasValueCount}");
                    throw staticValueExceptionFactory.InvalidStaticValue(staticValue.Name);
                }

                if (await context.StaticValues.AnyAsync(a => a.Name == staticValue.Name &&
                    a.ClientId == staticValue.ClientId &&
                    a.ModuleId == staticValue.ModuleId &&
                    a.ModuleApiId == staticValue.ModuleApiId &&
                    a.SubscriptionId == staticValue.SubscriptionId
                    ))
                {
                    _logger.LogWarning($"Duplicate StaticValue detected. Name={staticValue.Name}");
                    throw staticValueExceptionFactory.DuplicateStaticValue(staticValue.Name);
                }

                if (await context.StaticValues.AnyAsync(a => a.Id == staticValue.Id))
                {
                    _logger.LogWarning($"StaticValue with Id={staticValue.Id} already exists. Returning null.");
                    return null;
                }

                if (staticValue.ClientId.HasValue && await context.Clients
                                        .FirstOrDefaultAsync(c => c.Id == staticValue.ClientId) == null)
                {
                    _logger.LogWarning($"Client not found. ClientId={staticValue.ClientId.Value}");
                    throw clientExceptionFactory.ClientNotFound(staticValue.ClientId.Value);
                }

                if (staticValue.ModuleId.HasValue && await context.Modules
                                        .FirstOrDefaultAsync(c => c.Id == staticValue.ModuleId) == null)
                {
                    _logger.LogWarning($"Module not found. ModuleId={staticValue.ModuleId.Value}");
                    throw moduleExceptionFactory.ModuleNotFound(staticValue.ModuleId.Value);
                }

                ModuleApi moduleApi = null;
                if (staticValue.ModuleApiId.HasValue)
                {
                    moduleApi = await context.ModuleApis
                                        .FirstOrDefaultAsync(c => c.Id == staticValue.ModuleApiId);
                    if (moduleApi == null)
                    {
                        _logger.LogWarning($"ModuleApi not found. ModuleApiId={staticValue.ModuleApiId}");
                        throw moduleApiExceptionFactory.ModuleApiNotFound(staticValue.ModuleApiId.Value);
                    }
                    _logger.LogInformation($"ModuleApi found. moduleApi={moduleApi.ToSafeJson()}");
                }

                Subscription subscription = null;
                if (staticValue.SubscriptionId.HasValue)
                {
                    subscription = await context.Subscriptions
                                        .Include(x => x.SubscriptionApis)
                                        .FirstOrDefaultAsync(c => c.Id == staticValue.SubscriptionId);
                    if (subscription == null)
                    {
                        _logger.LogWarning($"Subscription not found. SubscriptionId={staticValue.SubscriptionId.Value}");
                        throw subscriptionExceptionFactory.SubscriptionNotFound(staticValue.SubscriptionId.Value);
                    }
                    _logger.LogInformation($"Subscription found. subscription={subscription.ToSafeJson()}");
                }


                context.StaticValues.Add(staticValue);
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"StaticValue saved successfully. Id={staticValue.Id}, Name={staticValue.Name}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error saving StaticValue to database. Id={staticValue.Id}, Name={staticValue.Name}");
                    throw;
                }
                finally
                {
                    if (staticValue.ClientId.HasValue)
                        await cacheService.RemoveClientAsync(staticValue.ClientId.Value);

                    if (staticValue.ModuleId.HasValue || staticValue.ModuleApiId.HasValue)
                        await cacheService.RemoveModuleApiAsync(staticValue.ModuleId ?? moduleApi.ModuleId);
                }


                //if (staticValue.ModuleApiId.HasValue && moduleApi != null)
                //{
                //    //await cacheService.RemoveModuleApiAsync(staticValue.ModuleApiId.Value);
                //    await cacheService.RemoveModuleAsync(moduleApi.ModuleId);
                //}

                if (staticValue.SubscriptionId.HasValue && subscription != null)
                    if (subscription.SubscriptionApis != null)
                        foreach (var item in subscription.SubscriptionApis)
                            await cacheService.RemoveSubscriptionPerApiAsync(staticValue.Subscription.ModuleId, item.ModuleApiId, staticValue.Subscription.ClientId);
                //await cacheService.RemoveSubscriptionAsync(subscription.ModuleId, subscription.ClientId);

                _logger.LogInformation($"AddStaticValueAsync completed successfully. Id={staticValue.Id}, Name={staticValue.Name}");
                return staticValue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in AddStaticValueAsync. StaticValue: Name={staticValue?.Name}, Id={staticValue?.Id}");
                throw staticValueExceptionFactory.InsertStaticValueError(staticValue.Name, staticValue.Id, ex.InnerException?.ToString());
            }

        }
        public Task<List<StaticValue>> GetStaticValueListAsync()
        {
            _logger.LogInformation($"Starting GetStaticValueListAsync. Retrieving all StaticValues.");
            return context.StaticValues.ToListAsync();
        }
        public async Task<List<StaticValue>> GetStaticValueWithTableNameAsync(string tableName, int id)
        {
            _logger.LogInformation($"Starting GetStaticValueWithTableNameAsync. TableName={tableName}, Id={id}");

            List<StaticValue> result = null;
            switch (tableName.ToLower())
            {
                case "client":
                    result = await context.StaticValues.Where(x => x.ClientId == id).ToListAsync();
                    _logger.LogInformation($"Retrieved {result?.Count ?? 0} StaticValues for Client. ClientId={id}");
                    break;
                case "module":
                    result = await context.StaticValues.Where(x => x.ModuleId == id).ToListAsync();
                    _logger.LogInformation($"Retrieved {result?.Count ?? 0} StaticValues for Module. ModuleId={id}");
                    break;
                case "moduleapi":
                    result = await context.StaticValues.Where(x => x.ModuleApiId == id).ToListAsync();
                    _logger.LogInformation($"Retrieved {result?.Count ?? 0} StaticValues for ModuleApi. ModuleApiId={id}");
                    break;
                case "subscription":
                    result = await context.StaticValues.Where(x => x.SubscriptionId == id).ToListAsync();
                    _logger.LogInformation($"Retrieved {result?.Count ?? 0} StaticValues for Subscription. SubscriptionId={id}");
                    break;
                default:
                    _logger.LogWarning($"Unknown table name provided. TableName={tableName}, Id={id}");
                    break;
            }

            if (result == null)
            {
                _logger.LogWarning($"StaticValue not found. TableName={tableName}, Id={id}");
                throw staticValueExceptionFactory.StaticValueNotFound(tableName, id);
            }

            _logger.LogInformation($"GetStaticValueWithTableNameAsync completed. TableName={tableName}, Id={id}, ResultCount={result.Count}");
            return result;
        }

        public async Task<StaticValue> UpdateStaticValueAsync(string tableName, StaticValue staticValueEdited)
        {
            _logger.LogInformation($"Starting UpdateStaticValueAsync. TableName={tableName}, StaticValue: Id={staticValueEdited?.Id}, Name={staticValueEdited?.Name}, Value={staticValueEdited?.Value}");

            var staticValue = await context.StaticValues
                .Include(x => x.Subscription)
                .Include(x => x.Subscription.SubscriptionApis)
                .Include(x => x.ModuleApi)
                .FirstOrDefaultAsync(c => c.Id == staticValueEdited.Id);

            if (staticValue == null)
            {
                _logger.LogWarning($"StaticValue not found for update. Id={staticValueEdited.Id}");
                throw staticValueExceptionFactory.StaticValueNotFound(staticValueEdited.Id);
            }

            _logger.LogInformation($"StaticValue found for update. staticValue : {staticValue.ToSafeJson()}");

            switch (tableName.ToLower())
            {
                case "client":
                    if (await context.StaticValues.AnyAsync(x => x.Name == staticValueEdited.Name && x.ClientId == staticValueEdited.ClientId && x.ClientId != null && x.Id != staticValueEdited.Id))
                    {
                        _logger.LogWarning($"Duplicate StaticValue detected for Client. Name={staticValueEdited.Name}, ClientId={staticValueEdited.ClientId}");
                        throw staticValueExceptionFactory.DuplicateStaticValue(staticValueEdited.Name);
                    }
                    break;
                case "module":
                    if (await context.StaticValues.AnyAsync(x => x.Name == staticValueEdited.Name && x.ModuleId == staticValueEdited.ModuleId && x.ModuleId != null && x.Id != staticValueEdited.Id))
                    {
                        _logger.LogWarning($"Duplicate StaticValue detected for Module. Name={staticValueEdited.Name}, ModuleId={staticValueEdited.ModuleId}");
                        throw staticValueExceptionFactory.DuplicateStaticValue(staticValueEdited.Name);
                    }
                    break;
                case "moduleapi":
                    if (await context.StaticValues.AnyAsync(x => x.Name == staticValueEdited.Name && x.ModuleApiId == staticValueEdited.ModuleApiId && x.ModuleApiId != null && x.Id != staticValueEdited.Id))
                    {
                        _logger.LogWarning($"Duplicate StaticValue detected for ModuleApi. Name={staticValueEdited.Name}, ModuleApiId={staticValueEdited.ModuleApiId}");
                        throw staticValueExceptionFactory.DuplicateStaticValue(staticValueEdited.Name);
                    }
                    break;
                case "subscription":
                    if (await context.StaticValues.AnyAsync(x => x.Name == staticValueEdited.Name && x.SubscriptionId == staticValueEdited.SubscriptionId && x.SubscriptionId != null && x.Id != staticValueEdited.Id))
                    {
                        _logger.LogWarning($"Duplicate StaticValue detected for Subscription. Name={staticValueEdited.Name}, SubscriptionId={staticValueEdited.SubscriptionId}");
                        throw staticValueExceptionFactory.DuplicateStaticValue(staticValueEdited.Name);
                    }
                    break;
                default:
                    _logger.LogWarning($"Unknown table name provided for update. TableName={tableName}");
                    break;
            }


            staticValue.Name = staticValueEdited.Name;
            staticValue.Value = staticValueEdited.Value;
            staticValue.Description = staticValueEdited.Description;
            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"StaticValue updated successfully. Id={staticValue.Id}, Name={staticValue.Name}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error saving StaticValue update to database. Id={staticValue.Id}, Name={staticValue.Name}");
                    throw;
                }
                finally
                {
                    switch (tableName.ToLower())
                    {
                        case "client":
                            await cacheService.RemoveClientAsync(staticValueEdited.ClientId.Value);
                            break;
                        case "module":
                            await cacheService.RemoveModuleApiAsync(staticValueEdited.ModuleId.Value);
                            break;
                        case "moduleapi":
                            //await cacheService.RemoveModuleApiAsync(staticValueEdited.ModuleApiId.Value);
                            if (staticValue.ModuleApi != null)
                                await cacheService.RemoveModuleApiAsync(staticValue.ModuleApi.ModuleId, new ModuleApiModel { Id = staticValue.ModuleApi.Id, ApiUrl = staticValue.ModuleApi.ApiUrl });
                            break;
                        case "subscription":
                            if (staticValue.Subscription.SubscriptionApis != null)
                                foreach (var item in staticValue.Subscription.SubscriptionApis)
                                    await cacheService.RemoveSubscriptionPerApiAsync(staticValue.Subscription.ModuleId, item.ModuleApiId, staticValue.Subscription.ClientId);
                            break;
                        default:
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in UpdateStaticValueAsync. TableName={tableName}, StaticValue: Id={staticValue.Id}, Name={staticValue.Name}");
                throw staticValueExceptionFactory.InsertStaticValueError(staticValue.Name, staticValue.Id, ex.InnerException?.ToString());
            }

            _logger.LogInformation($"UpdateStaticValueAsync completed successfully. Id={staticValue.Id}, Name={staticValue.Name}");
            return staticValue;
        }


        public async Task DeleteStaticValueAsync(Guid StaticValueId)
        {
            _logger.LogInformation($"Starting DeleteStaticValueAsync. StaticValueId={StaticValueId}");

            StaticValue staticValue = await context.StaticValues
              .Include(x => x.Subscription)
              .Include(x => x.Subscription.SubscriptionApis)
              .Include(x => x.ModuleApi)
              .FirstOrDefaultAsync(m => m.Id == StaticValueId);

            if (staticValue == null)
            {
                _logger.LogWarning($"StaticValue not found for deletion. StaticValueId={StaticValueId}");
                throw staticValueExceptionFactory.StaticValueNotFound(StaticValueId);
            }

            _logger.LogInformation($"StaticValue found for deletion. staticValue : {staticValue.ToSafeJson()}");

            try
            {
                context.StaticValues.Remove(staticValue);
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"StaticValue deleted successfully from database. Id={StaticValueId}, Name={staticValue.Name}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting StaticValue from database. Id={StaticValueId}, Name={staticValue.Name}");
                    throw;
                }
                finally
                {
                    if (staticValue.ClientId.HasValue)
                        await cacheService.RemoveClientAsync(staticValue.ClientId.Value);

                    if (staticValue.ModuleId.HasValue)
                        await cacheService.RemoveModuleApiAsync(staticValue.ModuleId.Value);

                    if (staticValue.ModuleApiId.HasValue)
                        if (staticValue.ModuleApi != null)
                            await cacheService.RemoveModuleApiAsync(staticValue.ModuleApi.ModuleId, new ModuleApiModel { Id = staticValue.ModuleApi.Id, ApiUrl = staticValue.ModuleApi.ApiUrl });

                    if (staticValue.SubscriptionId.HasValue && staticValue.Subscription.SubscriptionApis != null)
                        foreach (var item in staticValue.Subscription.SubscriptionApis)
                            await cacheService.RemoveSubscriptionPerApiAsync(staticValue.Subscription.ModuleId, item.ModuleApiId, staticValue.Subscription.ClientId);
                }

                _logger.LogInformation($"DeleteStaticValueAsync completed successfully. StaticValueId={StaticValueId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in DeleteStaticValueAsync. StaticValueId={StaticValueId}");
                throw staticValueExceptionFactory.InvalidStaticValueDelete(StaticValueId, ex);
            }

        }

    }
}