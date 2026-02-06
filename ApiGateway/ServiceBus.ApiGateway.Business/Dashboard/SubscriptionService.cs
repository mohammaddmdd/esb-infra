using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Models;
using Microsoft.Extensions.Logging;
using System;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly BaseContext context;
        private readonly ISubscriptionExceptionFactory _subscriptionExceptionFactory;
        private readonly IModuleEndpointExceptionFactory _moduleEndpointExceptionFactory;
        private readonly IClientExceptionFactory _clientExceptionFactory;
        private readonly IDashboardCacheService cacheService;
        private readonly IModuleExceptionFactory _moduleExceptionFactory;
        private readonly IModuleApiExceptionFactory _moduleApiExceptionFactory;
        private readonly ILogger<SubscriptionService> logger;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;

        public SubscriptionService(BaseContext context, ISubscriptionExceptionFactory subscriptionExceptionFactory,
            IModuleApiExceptionFactory moduleApiExceptionFactory, IModuleExceptionFactory moduleExceptionFactory,
            IModuleEndpointExceptionFactory moduleEndpointExceptionFactory, IClientExceptionFactory clientExceptionFactory,
            IDashboardCacheService cacheService, ILogger<SubscriptionService> logger, IBulkUpdateFieldService bulkUpdateFieldService)
        {
            this.context = context;
            _subscriptionExceptionFactory = subscriptionExceptionFactory;
            _moduleEndpointExceptionFactory = moduleEndpointExceptionFactory;
            _clientExceptionFactory = clientExceptionFactory;
            _moduleExceptionFactory = moduleExceptionFactory;
            _moduleApiExceptionFactory = moduleApiExceptionFactory;
            this.cacheService = cacheService;
            this.logger = logger;
            _bulkUpdateFieldService = bulkUpdateFieldService;
        }

        public async Task DeleteSubscriptionAsync(int subscriptionId)
        {
            logger.LogInformation($"Starting DeleteSubscriptionAsync: subscriptionId: {subscriptionId}");

            Subscription subscription = await context
                .Subscriptions
                .Include(i => i.SubscriptionApis)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId);

            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription found and fetched for deletation: subscription : {subscription.ToSafeJson()}");

            bool subscriptionApisExists = await context
                .SubscriptionApis
                .AnyAsync(s => s.SubscriptionId == subscriptionId);

            if (subscriptionApisExists)
            {
                logger.LogWarning($"Cannot delete subscription with existing subscription APIs: subscriptionId: {subscriptionId}");
                throw _subscriptionExceptionFactory.InvalidSubscriptionDelete(subscriptionId);
            }


            bool subscriptionEndpointsExists = await context
                .SubscriptionEndpoints
                .AnyAsync(s => s.SubscriptionId == subscriptionId);

            if (subscriptionEndpointsExists)
            {
                logger.LogWarning($"Cannot delete subscription with existing subscription endpoints: subscriptionId: {subscriptionId}");
                throw _subscriptionExceptionFactory.InvalidSubscriptionDelete(subscriptionId);
            }


            bool subscriptionIpLimitationExists = await context
               .SubscriptionIpLimitations
               .AnyAsync(s => s.SubscriptionId == subscriptionId);

            if (subscriptionIpLimitationExists)
            {
                logger.LogWarning($"Cannot delete subscription with existing IP limitations: subscriptionId: {subscriptionId}");
                throw _subscriptionExceptionFactory.InvalidSubscriptionDelete(subscriptionId);
            }


            context.Subscriptions.Remove(subscription);
            try
            {

                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"Subscription deleted successfully: subscriptionId: {subscriptionId}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var moduleApi in subscription.SubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId, moduleApi.ModuleApiId, subscription.ClientId);
                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }


            //await cacheService.RemoveSubscriptionAsync(subscription.ModuleId, subscription.ClientId);
        }

        public async Task<Subscription> GetSubscriptionByIdAsync(int subscriptionId)
        {
            logger.LogInformation($"Starting GetSubscriptionByIdAsync: subscriptionId: {subscriptionId}");

            Subscription subscription = await context
                .Subscriptions
                .Include(s => s.Module)
                .Include(s => s.Client.Customer)
                .Include(s => s.Client)
                .FirstOrDefaultAsync(sub => sub.Id == subscriptionId);

            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription fetched successfully. Subscription : {subscription.ToSafeJson()}");

            return subscription;
        }

        public async Task<List<SubscriptionIpLimitation>> GetSubscriptionIpLimitationListAsync(int subscriptionId)
        {
            logger.LogInformation($"Starting GetSubscriptionIpLimitationListAsync: subscriptionId: {subscriptionId}");

            bool subscriptionExists = await context
               .Subscriptions
               .AnyAsync(s => s.Id == subscriptionId);

            if (!subscriptionExists)
            {
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);
            }

            var result = await context
                .SubscriptionIpLimitations
                .Where(s => s.SubscriptionId == subscriptionId)
                .ToListAsync();

            logger.LogInformation($"SubscriptionIpLimitations fetched successfully: subscriptionId: {subscriptionId}, count: {result.Count}");

            return result;
        }

        public async Task<List<Subscription>> GetSubscriptionListAsync(int? clientId)
        {
            IQueryable<Subscription> query = context.Subscriptions
                .Include(s => s.Module)
                .Include(s => s.Client.Customer)
                .Include(s => s.Client);

            if (clientId.HasValue)
                query = query.Where(s => s.ClientId == clientId);

            return await query.ToListAsync();
        }

        public async Task<List<SubscriptionEndpoint>> GetSubscriptionEndpointListAsync(int subscriptionId)
        {
            return await context
               .SubscriptionEndpoints
               .Include(s => s.ModuleEndPoint)
               .Include(s => s.Subscription)
               .Where(s => s.SubscriptionId == subscriptionId)
               .ToListAsync();
        }

        public async Task<Subscription> CreateSubscriptionAsync(int moduleId, int clientId, bool isActive)
        {
            logger.LogInformation($"Starting CreateSubscriptionAsync: moduleId: {moduleId}, clientId: {clientId}, isActive: {isActive}");

            bool moduleExists = await context.Modules.AnyAsync(module => module.Id == moduleId);

            if (!moduleExists)
            {
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);
            }

            bool clientExists = await context.Clients.AnyAsync(client => client.Id == clientId);

            if (!clientExists)
            {
                throw _clientExceptionFactory.ClientNotFound(moduleId);
            }

            bool subscriptionExists = await context.Subscriptions.AnyAsync(s => s.ModuleId == moduleId && s.ClientId == clientId);

            if (subscriptionExists)
            {
                logger.LogWarning($"Duplicate subscription found: moduleId: {moduleId}, clientId: {clientId}");
                throw _subscriptionExceptionFactory.DuplicateSubscription();
            }

            Subscription subscription = new Subscription
            {
                ClientId = clientId,
                ModuleId = moduleId,
                IsActive = isActive
            };

            context.Subscriptions.Add(subscription);
            try
            {
                await context.SaveChangesAsync(true);
                logger.LogInformation($"Subscription created successfully: subscriptionId: {subscription.Id}, moduleId: {moduleId}, clientId: {clientId}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }
            return subscription;
        }

        public async Task<Subscription> UpdateSubscriptionAsync(int subscriptionId, bool isActive)
        {
            logger.LogInformation($"Starting UpdateSubscriptionAsync: subscriptionId: {subscriptionId}, isActive: {isActive}");

            Subscription subscription = await context
                .Subscriptions
                .Include(i => i.Client)
                .Include(i => i.Client.Customer)
                .Include(i => i.Module)
                .Include(i => i.SubscriptionApis)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId);

            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription found and fetched for update . subscription : {subscription.ToSafeJson()}");

            subscription.IsActive = isActive;

            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"Subscription updated successfully: subscriptionId: {subscriptionId}, isActive: {isActive}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var moduleApi in subscription.SubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId, moduleApi.ModuleApiId,
                            subscription.ClientId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }



            //await cacheService.RemoveSubscriptionAsync(subscription.ModuleId, subscription.ClientId);

            return subscription;
        }

        public async Task<bool> BulkUpdateEnabledAsync(IEnumerable<int> ids, bool enabled, CancellationToken cancellationToken = default)
        {
            logger.LogInformation($"Starting BulkUpdateEnabledAsync: subscriptionIdsCount: {ids?.Count() ?? 0}, enabled: {enabled}");

            var subscriptions = await context
                .Subscriptions
                .Include(i => i.Client)
                .Include(i => i.Client.Customer)
                .Include(i => i.Module)
                .Include(i => i.SubscriptionApis)
                .Where(s => ids.Contains(s.Id))
                .ToListAsync(cancellationToken);

            if(subscriptions == null || !subscriptions.Any())
                throw new ArgumentException("Not any subscriptions associated to the given ids were found");

            if (subscriptions.Count < ids.Count())
                throw new ArgumentException("Some of the requested subscriptions associated to the given ids not found.");

            logger.LogInformation($"Found {subscriptions.Count} subscriptions to update");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<Subscription, int, bool>(context, ids, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

                logger.LogInformation($"Bulk update completed successfully: updatedCount: {subscriptions.Count}, enabled: {enabled}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                List<Task> cacheTasks = new();

                foreach (var subscription in subscriptions)
                {
                    foreach (var moduleApi in subscription.SubscriptionApis)
                        cacheTasks.Add(cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId, moduleApi.ModuleApiId,
                            subscription.ClientId));
                }

                try
                {
                    await Task.WhenAll(cacheTasks);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "error while bulk deleting module apis of updated subscriptions.");
                    throw;
                }
            }

            return result;
        }

        public async Task UpdateSubscriptionApisAsync(int subscriptionId, List<SubscriptionApiAddModel> addSubscriptionApis, List<SubscriptionApiUpdateModel> updateSubscriptionApis)
        {
            logger.LogInformation($"Starting UpdateSubscriptionApisAsync: subscriptionId: {subscriptionId}, addCount: {addSubscriptionApis?.Count ?? 0}, updateCount: {updateSubscriptionApis?.Count ?? 0}");
            logger.LogDebug($"Starting UpdateSubscriptionApisAsync: subscriptionId: {subscriptionId}, add: {addSubscriptionApis?.ToSafeJson()}, update: {updateSubscriptionApis?.ToSafeJson()}");

            Subscription subscription = await context
                .Subscriptions
                .FirstOrDefaultAsync(s => s.Id == subscriptionId);

            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription found . subscription : {subscription.ToSafeJson()} ");

            var availableModuleApis = await context.ModuleApis.Where(m => m.ModuleId == subscription.ModuleId).Select(m => new { m.Id, m.MethodType }).ToListAsync();
            List<int> addedModuleApiIds = addSubscriptionApis.Select(m => m.ModuleApiId).ToList();

            if (addedModuleApiIds.Count > 0)
            {
                bool subscriptionAlreadyExists = await context.SubscriptionApis.AnyAsync(s => s.SubscriptionId == subscriptionId && addedModuleApiIds.Contains(s.ModuleApiId));

                if (subscriptionAlreadyExists)
                {
                    logger.LogWarning($"Subscription API already exists: subscriptionId: {subscriptionId}");
                    throw _subscriptionExceptionFactory.SubscriptionApiExists();
                }


                bool validModuleApi = addedModuleApiIds.All(addedId => availableModuleApis.Select(m => m.Id).Contains(addedId));
                if (!validModuleApi)
                {
                    logger.LogWarning($"Some ModuleApis do not belong to module: subscriptionId: {subscriptionId}, moduleId: {subscription.ModuleId}");
                    throw _moduleApiExceptionFactory.ModuleApiNotBelongToModule();
                }


                var requestEncryptions = addSubscriptionApis.Where(a => a.IsRequestEncryptionMandatory == true).Select(a => a.ModuleApiId).ToList();
                int invalidId = availableModuleApis.Where(m => m.MethodType == HttpMethodType.Get && requestEncryptions.Contains(m.Id))
                    .Select(m => m.Id).FirstOrDefault();
                if (invalidId > 0)
                {
                    logger.LogWarning($"Cannot encrypt GET request: moduleApiId: {invalidId}, subscriptionId: {subscriptionId}");
                    throw _subscriptionExceptionFactory.UnableToEncryptGetRequest(invalidId);
                }

                foreach (var addedSubscriptionApi in addSubscriptionApis)
                {
                    SubscriptionApi subscriptionApi = new SubscriptionApi
                    {
                        SubscriptionId = subscription.Id,
                        ModuleApiId = addedSubscriptionApi.ModuleApiId,
                        Port = addedSubscriptionApi.Port,
                        IsRequestEncryptionMandatory = addedSubscriptionApi.IsRequestEncryptionMandatory,
                        IsResponseEncryptionMandatory = addedSubscriptionApi.IsResponseEncryptionMandatory,
                        IsResponseSignMandatory = addedSubscriptionApi.IsResponseSignMandatory,
                        IsActive = true
                    };

                    context.SubscriptionApis.Add(subscriptionApi);
                }
            }

            List<int> updatedSubscriptionIds = updateSubscriptionApis.Select(m => m.SubscriptionApiId).ToList();
            List<SubscriptionApi> subscriptionApis = await context
                    .SubscriptionApis
                    .Where(s => s.SubscriptionId == subscriptionId && updatedSubscriptionIds.Contains(s.Id))
                    .ToListAsync();

            foreach (var updatedSubscriptionApi in updateSubscriptionApis)
            {
                SubscriptionApi subscriptionApi = subscriptionApis.Find(s => s.Id == updatedSubscriptionApi.SubscriptionApiId);

                if (subscriptionApi == null)
                    throw _subscriptionExceptionFactory.SubscriptionNotFound(updatedSubscriptionApi.SubscriptionApiId);

                if (updatedSubscriptionApi.IsRequestEncryptionMandatory
                    && availableModuleApis.Any(m => m.Id == subscriptionApi.ModuleApiId && m.MethodType == HttpMethodType.Get))
                {
                    logger.LogWarning($"Cannot encrypt GET request: subscriptionApiId: {updatedSubscriptionApi.SubscriptionApiId}");
                    throw _subscriptionExceptionFactory.UnableToEncryptGetRequest(updatedSubscriptionApi.SubscriptionApiId);
                }

                subscriptionApi.IsActive = updatedSubscriptionApi.IsActive;
                subscriptionApi.IsRequestEncryptionMandatory = updatedSubscriptionApi.IsRequestEncryptionMandatory;
                subscriptionApi.IsResponseEncryptionMandatory = updatedSubscriptionApi.IsResponseEncryptionMandatory;
                subscriptionApi.IsResponseSignMandatory = updatedSubscriptionApi.IsResponseSignMandatory;
                subscriptionApi.Port = updatedSubscriptionApi.Port;

            }

            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"SubscriptionApis updated successfully: subscriptionId: {subscriptionId}, addedCount: {addSubscriptionApis?.Count ?? 0}, updatedCount: {updateSubscriptionApis?.Count ?? 0}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var updatedSubscriptionApi in updateSubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId,
                            subscriptionApis.Find(s => s.Id == updatedSubscriptionApi.SubscriptionApiId).ModuleApiId, subscription.ClientId);

                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }

        }

        public async Task UpdateSubscriptionEndpointsAsync(int subscriptionId, List<SubscriptionEndpointAddModel> addSubscriptionEndpoints, List<SubscriptionEndpointUpdateModel> updateSubscriptionEndpoints)
        {
            logger.LogInformation($"Starting UpdateSubscriptionEndpointsAsync: subscriptionId: {subscriptionId}, addCount: {addSubscriptionEndpoints?.Count ?? 0}, updateCount: {updateSubscriptionEndpoints?.Count ?? 0}");
            logger.LogDebug($"Starting UpdateSubscriptionEndpointsAsync: subscriptionId: {subscriptionId}, addCount: {addSubscriptionEndpoints?.ToSafeJson()}, update: {updateSubscriptionEndpoints?.ToSafeJson()}");

            Subscription subscription = await context
                .Subscriptions
                .Include(i => i.SubscriptionApis)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId);

            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription found . subscription : {subscription.ToSafeJson()} ");

            List<int> addedModuleEndpointIds = addSubscriptionEndpoints.Select(m => m.ModuleEndpointId).ToList();

            if (addedModuleEndpointIds.Count > 0)
            {
                bool subscriptionEndpointAlreadyExists = await context.SubscriptionEndpoints.AnyAsync(s => s.SubscriptionId == subscriptionId && addedModuleEndpointIds.Contains(s.ModuleEndPointId));

                if (subscriptionEndpointAlreadyExists)
                {
                    logger.LogWarning($"Subscription endpoint already exists: subscriptionId: {subscriptionId}");
                    throw _subscriptionExceptionFactory.SubscriptionEndpointExists();
                }

                var availableModuleEndpointIds = await context.ModuleEndPoints.Where(m => m.ModuleId == subscription.ModuleId).Select(m => m.Id).ToListAsync();

                bool validModuleEndPoint = addedModuleEndpointIds.All(addedId => availableModuleEndpointIds.Contains(addedId));

                if (!validModuleEndPoint)
                {
                    logger.LogWarning($"Some ModuleEndpoints do not belong to module: subscriptionId: {subscriptionId}, moduleId: {subscription.ModuleId}");
                    throw _moduleEndpointExceptionFactory.ModuleEndPointNotBelongToModule();
                }


                foreach (var addedSubscriptionEndpoint in addSubscriptionEndpoints)
                {
                    SubscriptionEndpoint subscriptionEndpoint = new SubscriptionEndpoint
                    {
                        SubscriptionId = subscription.Id,
                        ModuleEndPointId = addedSubscriptionEndpoint.ModuleEndpointId,
                        Order = addedSubscriptionEndpoint.Order,
                        Weight = addedSubscriptionEndpoint.Weight,
                        IsActive = true
                    };

                    context.SubscriptionEndpoints.Add(subscriptionEndpoint);
                }
            }

            List<int> updatedSubscriptionIds = updateSubscriptionEndpoints.Select(m => m.SubscriptionEndpointId).ToList();

            List<SubscriptionEndpoint> subscriptionEndpoints = await context
                .SubscriptionEndpoints
                .Where(s => s.SubscriptionId == subscriptionId && updatedSubscriptionIds.Contains(s.Id))
                .ToListAsync();

            foreach (var updatedSubscriptionEndpoint in updateSubscriptionEndpoints)
            {
                SubscriptionEndpoint subscriptionEndpoint = subscriptionEndpoints.Find(s => s.Id == updatedSubscriptionEndpoint.SubscriptionEndpointId);

                if (subscriptionEndpoint == null)
                    throw _subscriptionExceptionFactory.SubscriptionEndpointNotFound(updatedSubscriptionEndpoint.SubscriptionEndpointId);

                subscriptionEndpoint.IsActive = updatedSubscriptionEndpoint.IsActive;
                subscriptionEndpoint.Order = updatedSubscriptionEndpoint.Order;
                subscriptionEndpoint.Weight = updatedSubscriptionEndpoint.Weight;
            }

            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"SubscriptionEndpoints updated successfully: subscriptionId: {subscriptionId}, addedCount: {addSubscriptionEndpoints?.Count ?? 0}, updatedCount: {updateSubscriptionEndpoints?.Count ?? 0}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var moduleApi in subscription.SubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId, moduleApi.ModuleApiId, subscription.ClientId);
                }


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }
        }

        public async Task<List<SubscriptionApi>> GetSubscriptionApiListAsync(int subscriptionId)
        {
            logger.LogInformation($"Starting GetSubscriptionApiListAsync: subscriptionId: {subscriptionId}");

            Subscription subscription = await context
                .Subscriptions
                .FirstOrDefaultAsync(s => s.Id == subscriptionId);

            if (subscription == null)
            {
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);
            }

            logger.LogInformation($"Subscription found . subscription : {subscription.ToSafeJson()} ");

            var result = await context
                .SubscriptionApis
                .Where(s => s.SubscriptionId == subscriptionId)
                .ToListAsync();

            logger.LogInformation($"SubscriptionApis fetched successfully: subscriptionId: {subscriptionId}, count: {result.Count}");

            return result;
        }

        public async Task UpdateSubscriptionIpLimitation(int subscriptionId, List<SubscriptionIpLimitationAddModel> addedIpLimitations, List<SubscriptionIpLimitationUpdateModel> modifiedIpLimidations, List<int> deletedIpLimitationIds)
        {
            logger.LogInformation($"Starting UpdateSubscriptionIpLimitation: subscriptionId: {subscriptionId}, addedCount: {addedIpLimitations?.Count ?? 0}, modifiedCount: {modifiedIpLimidations?.Count ?? 0}, deletedCount: {deletedIpLimitationIds?.Count ?? 0}");
            logger.LogDebug($"Starting UpdateSubscriptionIpLimitation: subscriptionId: {subscriptionId}, added: {addedIpLimitations?.ToSafeJson()}, modified: {modifiedIpLimidations?.ToSafeJson()}, deleted: {deletedIpLimitationIds?.ToSafeJson()}");

            Subscription subscription = await context
                .Subscriptions
                .Include(i => i.SubscriptionApis)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId);

            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription found . subscription : {subscription.ToSafeJson()} ");

            var unionOfIpLimitations = addedIpLimitations.Select(a => new
            {
                a.FromIpAddress,
                a.ToIpAddress
            }).Concat(modifiedIpLimidations.Select(m => new
            {
                m.FromIpAddress,
                m.ToIpAddress
            }));
            var groupOfIpLimitation = unionOfIpLimitations.GroupBy(u => new { u.FromIpAddress, u.ToIpAddress }).Select(group => new
            {
                Key = group.Key,
                Count = group.Count()
            });
            var duplicatedIpLimitation = groupOfIpLimitation.Where(g => g.Count > 1).FirstOrDefault();
            if (duplicatedIpLimitation != null)
            {
                logger.LogWarning($"Duplicate IP limitation found: subscriptionId: {subscriptionId}, fromIP: {duplicatedIpLimitation.Key.FromIpAddress}, toIP: {duplicatedIpLimitation.Key.ToIpAddress}");
                throw _subscriptionExceptionFactory.DuplicateIpLimitation(duplicatedIpLimitation.Key.FromIpAddress, duplicatedIpLimitation.Key.ToIpAddress);
            }

            foreach (var addedIpLimitation in addedIpLimitations)
            {
                SubscriptionIpLimitation subscriptionIpLimitation = new SubscriptionIpLimitation
                {
                    FromIpAddress = addedIpLimitation.FromIpAddress,
                    ToIpAddress = addedIpLimitation.ToIpAddress,
                    SubscriptionId = subscriptionId
                };

                int count = await context.SubscriptionIpLimitations.CountAsync(
                     s => s.SubscriptionId == subscriptionId
                     && s.FromIpAddress == addedIpLimitation.FromIpAddress
                     && s.ToIpAddress == addedIpLimitation.ToIpAddress);
                if (count > 0)
                {
                    logger.LogWarning($"Duplicate IP limitation in database: subscriptionId: {subscriptionId}, fromIP: {addedIpLimitation.FromIpAddress}, toIP: {addedIpLimitation.ToIpAddress}");
                    throw _subscriptionExceptionFactory.DuplicateIpLimitation(addedIpLimitation.FromIpAddress, addedIpLimitation.ToIpAddress);
                }
                context.SubscriptionIpLimitations.Add(subscriptionIpLimitation);
            }

            logger.LogInformation($"{addedIpLimitations?.Count ?? 0} SubscriptionIpLimitations added to the context.");

            var changedIds = modifiedIpLimidations.Select(s => s.SubscriptionIpLimitationId).ToList();
            changedIds.AddRange(deletedIpLimitationIds);

            List<SubscriptionIpLimitation> toBeModifiedIpLimitations = await context
                .SubscriptionIpLimitations
                .Where(c => changedIds.Contains(c.Id) && c.SubscriptionId == subscriptionId)
                .ToListAsync();
            foreach (var modifiedIpLimidation in modifiedIpLimidations)
            {
                SubscriptionIpLimitation toBeModifiedIpLimitation = toBeModifiedIpLimitations.Find(m => m.Id == modifiedIpLimidation.SubscriptionIpLimitationId);
                if (toBeModifiedIpLimitation == null)
                {
                    throw _subscriptionExceptionFactory.SubscriptionIpLimitationNotFound(modifiedIpLimidation.SubscriptionIpLimitationId);
                }

                int count = await context.SubscriptionIpLimitations.CountAsync(
                    s => s.SubscriptionId == subscriptionId
                    && s.FromIpAddress == modifiedIpLimidation.FromIpAddress
                    && s.ToIpAddress == modifiedIpLimidation.ToIpAddress
                    && s.Id != modifiedIpLimidation.SubscriptionIpLimitationId);
                if (count > 0)
                {
                    logger.LogWarning($"Duplicate IP limitation during modification: subscriptionId: {subscriptionId}, fromIP: {modifiedIpLimidation.FromIpAddress}, toIP: {modifiedIpLimidation.ToIpAddress}");
                    throw _subscriptionExceptionFactory.DuplicateIpLimitation(modifiedIpLimidation.FromIpAddress, modifiedIpLimidation.ToIpAddress);
                }

                toBeModifiedIpLimitation.FromIpAddress = modifiedIpLimidation.FromIpAddress;
                toBeModifiedIpLimitation.ToIpAddress = modifiedIpLimidation.ToIpAddress;
            }

            logger.LogInformation($"{modifiedIpLimidations?.Count ?? 0} SubscriptionIpLimitations Updated from context.");

            foreach (var deletedIpLimitationId in deletedIpLimitationIds)
            {
                SubscriptionIpLimitation toBeDeletedModuleApi = toBeModifiedIpLimitations.Find(m => m.Id == deletedIpLimitationId);
                if (toBeDeletedModuleApi == null)
                    throw _subscriptionExceptionFactory.SubscriptionIpLimitationNotFound(deletedIpLimitationId);

                context.SubscriptionIpLimitations.Remove(toBeDeletedModuleApi);
            }

            logger.LogInformation($"{deletedIpLimitationIds?.Count ?? 0} SubscriptionIpLimitations removed from context.");

            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"SubscriptionIpLimitations updated successfully: subscriptionId: {subscriptionId}, addedCount: {addedIpLimitations?.Count ?? 0}, modifiedCount: {modifiedIpLimidations?.Count ?? 0}, deletedCount: {deletedIpLimitationIds?.Count ?? 0}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var moduleApi in subscription.SubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId, moduleApi.ModuleApiId, subscription.ClientId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }
        }

        public async Task UpdateSubscriptionGroupRulesAsync(int subscriptionId, List<SubscriptionApiRuleUpdateModel> subscriptionApiRuleUpdateModels, bool isOverride)
        {
            logger.LogInformation($"Starting UpdateSubscriptionGroupRulesAsync: subscriptionId: {subscriptionId}, rulesCount: {subscriptionApiRuleUpdateModels?.Count ?? 0}, isOverride: {isOverride}");
            logger.LogDebug($"Starting UpdateSubscriptionGroupRulesAsync: subscriptionId: {subscriptionId}, rulesCount: {subscriptionApiRuleUpdateModels?.ToSafeJson()} , subscriptionApiRuleUpdateModels : {subscriptionApiRuleUpdateModels?.ToSafeJson()} , isOverride: {isOverride}");

            Subscription subscription = await context.Subscriptions.Include(i => i.SubscriptionApis).Where(s => s.Id == subscriptionId).FirstOrDefaultAsync();
            if (subscription == null)
                throw _subscriptionExceptionFactory.SubscriptionNotFound(subscriptionId);

            logger.LogInformation($"Subscription found . subscription : {subscription.ToSafeJson()} ");

            InsertSubscriptionApis(subscription.ModuleId, subscription.Id, subscriptionApiRuleUpdateModels);
            InsertSubscriptionApiRules(subscription.Id, subscriptionApiRuleUpdateModels, isOverride);
            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"SubscriptionGroupRules updated successfully: subscriptionId: {subscriptionId}, rulesCount: {subscriptionApiRuleUpdateModels?.Count ?? 0}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var moduleApi in subscription.SubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscription.ModuleId, moduleApi.ModuleApiId, subscription.ClientId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }

        }

        public async Task RemoveCashByEndpointId(int endpointId)
        {
            logger.LogInformation($"Starting RemoveCashByEndpointId: endpointId: {endpointId}");
            var subscriptionEndpointList = context.SubscriptionEndpoints
                .Include(i => i.Subscription)
                .Include("Subscription.SubscriptionApis")
                .Where(w => w.ModuleEndPointId == endpointId).ToList();

            logger.LogInformation($"Removing cache for {subscriptionEndpointList.Count} subscription endpoints by endpointId: {endpointId}");

            foreach (var subscriptionEndpoint in subscriptionEndpointList)
                foreach (var subscriptionApi in subscriptionEndpoint.Subscription.SubscriptionApis)
                    await cacheService.RemoveSubscriptionPerApiAsync(subscriptionEndpoint.Subscription.ModuleId,
                        subscriptionApi.ModuleApiId, subscriptionEndpoint.Subscription.ClientId);

        }
        public async Task RemoveCashEndpointByModuleId(int moduleId)
        {
            logger.LogInformation($"Starting RemoveCashEndpointByModuleId: moduleId: {moduleId}");
            var subscriptionEndpointList = context.SubscriptionEndpoints
                .Include(i => i.Subscription)
                .Include("Subscription.SubscriptionApis")
                .Where(w => w.Subscription.ModuleId == moduleId).ToList();

            logger.LogInformation($"Removing cache for {subscriptionEndpointList.Count} subscription endpoints by moduleId: {moduleId}");

            foreach (var subscriptionEndpoint in subscriptionEndpointList)
                foreach (var subscriptionApi in subscriptionEndpoint.Subscription.SubscriptionApis)
                    await cacheService.RemoveSubscriptionPerApiAsync(subscriptionEndpoint.Subscription.ModuleId,
                        subscriptionApi.ModuleApiId, subscriptionEndpoint.Subscription.ClientId);

        }


        private void InsertSubscriptionApis(int moduleId, int subscriptionId, List<SubscriptionApiRuleUpdateModel> subscriptionApiRuleUpdateModels)
        {
            var moduleApis = context.ModuleApis.Where(m => m.ModuleId == moduleId).ToList();
            foreach (var moduleApi in moduleApis)
            {
                var subscriptionApi = context.SubscriptionApis.Where(s => s.ModuleApiId == moduleApi.Id && s.SubscriptionId == subscriptionId).FirstOrDefault();
                if (subscriptionApi == null)
                {
                    context.SubscriptionApis.Add(new SubscriptionApi
                    {
                        SubscriptionId = subscriptionId,
                        ModuleApiId = moduleApi.Id,
                        IsActive = false,
                        IsRequestEncryptionMandatory = false,
                        IsResponseEncryptionMandatory = false,
                        IsResponseSignMandatory = false,
                        SubscriptionApiRules = new CustomList<SubscriptionApiRule>(subscriptionApiRuleUpdateModels.Select(m => new SubscriptionApiRule
                        {
                            PeriodType = m.PeriodType,
                            CallsCount = m.CallsCount
                        }).ToList())
                    });
                }
            }
        }

        private void InsertSubscriptionApiRules(int subscriptionId, List<SubscriptionApiRuleUpdateModel> subscriptionApiRuleUpdateModels, bool isOverride)
        {
            var subscriptionApis = context.SubscriptionApis.Where(s => s.SubscriptionId == subscriptionId).ToList();
            foreach (var subscriptionApi in subscriptionApis)
            {
                foreach (var ruleUpdateModel in subscriptionApiRuleUpdateModels)
                {
                    var subscriptionApiRule = context.SubscriptionApiRules.Where(s => s.SubscriptionApiId == subscriptionApi.Id && s.PeriodType == ruleUpdateModel.PeriodType).FirstOrDefault();
                    if (subscriptionApiRule == null)
                    {
                        context.SubscriptionApiRules.Add(new SubscriptionApiRule
                        {
                            PeriodType = ruleUpdateModel.PeriodType,
                            CallsCount = ruleUpdateModel.CallsCount,
                            SubscriptionApiId = subscriptionApi.Id
                        });
                    }
                    else
                    if (isOverride && subscriptionApi.IsActive)
                    {
                        subscriptionApiRule.CallsCount = ruleUpdateModel.CallsCount;
                    }
                }
            }
        }

        public async Task DeleteSubscriptionEndPointAsync(int subscriptionEndPointId)
        {
            logger.LogInformation($"Starting DeleteSubscriptionEndPointAsync: subscriptionEndPointId: {subscriptionEndPointId}");

            var subscriptionEndPoint = await context
                .SubscriptionEndpoints
                .Include(i => i.Subscription)
                .Include("Subscription.SubscriptionApis")
                .FirstOrDefaultAsync(s => s.Id == subscriptionEndPointId);

            if (subscriptionEndPoint == null)
                throw _subscriptionExceptionFactory.SubscriptionEndpointNotFound(subscriptionEndPointId);

            logger.LogInformation($"SubscriptionEndpoint found: subscriptionEndPointId: {subscriptionEndPointId}, subscriptionId: {subscriptionEndPoint.SubscriptionId}, moduleEndPointId: {subscriptionEndPoint.ModuleEndPointId}");


            context.SubscriptionEndpoints.Remove(subscriptionEndPoint);
            try
            {

                try
                {
                    await context.SaveChangesAsync(true);
                    logger.LogInformation($"SubscriptionEndpoint deleted successfully: subscriptionEndPointId: {subscriptionEndPointId}, subscriptionId: {subscriptionEndPoint.SubscriptionId}");
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    foreach (var subscriptionApi in subscriptionEndPoint.Subscription.SubscriptionApis)
                        await cacheService.RemoveSubscriptionPerApiAsync(subscriptionEndPoint.Subscription.ModuleId,
                            subscriptionApi.ModuleApiId, subscriptionEndPoint.Subscription.ClientId);

                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SaveChangeError");
            }
        }
    }

}