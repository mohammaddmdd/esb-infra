using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class AMQueueService : IAMQueueService
    {
        private readonly BaseContext context;
        private readonly IMapper mapper;
        private readonly IAMQueueExceptionFactory aMQueueExceptionFactory;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;
        private readonly IDashboardCacheService cacheService;
        private readonly ILogger<AMQueueService> _logger;

        public AMQueueService(
            BaseContext context,
            IMapper mapper,
            IDashboardCacheService cacheService,
            IAMQueueExceptionFactory aMQueueExceptionFactory,
            IBulkUpdateFieldService bulkUpdateFieldService,
            ILogger<AMQueueService> logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.cacheService = cacheService;
            this.aMQueueExceptionFactory = aMQueueExceptionFactory;
            _bulkUpdateFieldService = bulkUpdateFieldService;
            _logger = logger;
        }

        public async Task<List<AMQueue>> GetAMQueueListAsync()
        {
            _logger.LogInformation($"{nameof(GetAMQueueListAsync)} started");

            try
            {
                var result = await context.AMQueues.ToListAsync();
                if (result.Any())
                    _logger.LogInformation($"{nameof(GetAMQueueListAsync)} completed successfully");
                else
                    _logger.LogInformation($"{nameof(GetAMQueueListAsync)} finished successfully without any fetched data.");

                    return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetAMQueueListAsync)} failed");
                throw;
            }
        }

        public async Task<AMQueue> AddAMQueueAsync(AMQueue aMQueue)
        {
            _logger.LogInformation($"{nameof(AddAMQueueAsync)} started - aMQueue: {aMQueue?.ToSafeJson()}");

            try
            {
                if (await context.AMQueues.AnyAsync(a => a.Id == aMQueue.Id))
                {
                    _logger.LogWarning($"{nameof(AddAMQueueAsync)} - Duplicate AMQueue detected - QueueId: {aMQueue.Id}");
                    throw aMQueueExceptionFactory.DuplicateAMQueue(aMQueue);
                }

                if (aMQueue.ConcurrentConsumerCount < 1)
                {
                    _logger.LogWarning($"{nameof(AddAMQueueAsync)} - Invalid ConcurrentConsumerCount - QueueId: {aMQueue.Id}, Value: {aMQueue.ConcurrentConsumerCount}");
                    throw aMQueueExceptionFactory.InvalidConcurrentConsumerCount(aMQueue.ConcurrentConsumerCount);
                }

                if (aMQueue.MaxIncomingRequestCheckingInterval < 1)
                {
                    _logger.LogWarning($"{nameof(AddAMQueueAsync)} - Invalid MaxIncomingRequestCheckingInterval - QueueId: {aMQueue.Id}, Value: {aMQueue.MaxIncomingRequestCheckingInterval}");
                    throw aMQueueExceptionFactory.InvalidMaxIncomingRequestCheckingInterval(aMQueue.MaxIncomingRequestCheckingInterval);
                }

                if (aMQueue.MaxIncomingRequestCount < 1)
                {
                    _logger.LogWarning($"{nameof(AddAMQueueAsync)} - Invalid MaxIncomingRequestCount - QueueId: {aMQueue.Id}, Value: {aMQueue.MaxIncomingRequestCount}");
                    throw aMQueueExceptionFactory.InvalidMaxIncomingRequestCount(aMQueue.MaxIncomingRequestCount);
                }

                if (aMQueue.MaxCount < 1)
                {
                    _logger.LogWarning($"{nameof(AddAMQueueAsync)} - Invalid MaxCount - QueueId: {aMQueue.Id}, Value: {aMQueue.MaxCount}");
                    throw aMQueueExceptionFactory.InvalidMaxCount(aMQueue.MaxCount);
                }

                if (aMQueue.MaxTime < 1)
                {
                    _logger.LogWarning($"{nameof(AddAMQueueAsync)} - Invalid MaxTime - QueueId: {aMQueue.Id}, Value: {aMQueue.MaxTime}");
                    throw aMQueueExceptionFactory.InvalidMaxTime(aMQueue.MaxTime);
                }

                aMQueue.LastModifiedDate = DateTime.Now;
                context.AMQueues.Add(aMQueue);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"{nameof(AddAMQueueAsync)} completed successfully - QueueId: {aMQueue.Id}, InBondQueueName: {aMQueue.InBondQueueName}, OutBondQueueName: {aMQueue.OutBondQueueName}");

                return aMQueue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddAMQueueAsync)} failed - QueueId: {aMQueue?.Id}, InBondQueueName: {aMQueue?.InBondQueueName}, OutBondQueueName: {aMQueue?.OutBondQueueName}");
                throw aMQueueExceptionFactory.InsertAMQueueError(aMQueue.InBondQueueName + "_" + aMQueue.OutBondQueueName, aMQueue.Id, ex.InnerException?.ToString());
            }

        }


        public async Task<AMQueue> UpdateAMQueueAsync(AMQueue aMQueueEdited)
        {
            _logger.LogInformation($"{nameof(UpdateAMQueueAsync)} started - aMQueueEdited : {aMQueueEdited?.ToSafeJson()}");

            try
            {
                var aMQueue = await context.AMQueues
                    .FirstOrDefaultAsync(c => c.Id == aMQueueEdited.Id);

                if (aMQueue == null)
                {
                    _logger.LogWarning($"{nameof(UpdateAMQueueAsync)} - AMQueue not found - QueueId: {aMQueueEdited.Id}");
                    throw aMQueueExceptionFactory.AMQueueNotFound(aMQueueEdited.Id);
                }

                //if (await context.AMQueues.AnyAsync(x => (x.InBondQueueName == aMQueueEdited.InBondQueueName ||
                //     (!string.IsNullOrEmpty(aMQueue.OutBondQueueName) &&  x.OutBondQueueName == aMQueueEdited.OutBondQueueName)) && x.Id != aMQueueEdited.Id))
                //    throw aMQueueExceptionFactory.DuplicateAMQueue(aMQueueEdited);

                if (aMQueueEdited.ConcurrentConsumerCount < 1)
                {
                    _logger.LogWarning($"{nameof(UpdateAMQueueAsync)} - Invalid ConcurrentConsumerCount - QueueId: {aMQueueEdited.Id}, Value: {aMQueueEdited.ConcurrentConsumerCount}");
                    throw aMQueueExceptionFactory.InvalidConcurrentConsumerCount(aMQueueEdited.ConcurrentConsumerCount);
                }

                if (aMQueueEdited.MaxIncomingRequestCheckingInterval < 1)
                {
                    _logger.LogWarning($"{nameof(UpdateAMQueueAsync)} - Invalid MaxIncomingRequestCheckingInterval - QueueId: {aMQueueEdited.Id}, Value: {aMQueueEdited.MaxIncomingRequestCheckingInterval}");
                    throw aMQueueExceptionFactory.InvalidMaxIncomingRequestCheckingInterval(aMQueueEdited.MaxIncomingRequestCheckingInterval);
                }

                if (aMQueueEdited.MaxIncomingRequestCount < 1)
                {
                    _logger.LogWarning($"{nameof(UpdateAMQueueAsync)} - Invalid MaxIncomingRequestCount - QueueId: {aMQueueEdited.Id}, Value: {aMQueueEdited.MaxIncomingRequestCount}");
                    throw aMQueueExceptionFactory.InvalidMaxIncomingRequestCount(aMQueueEdited.MaxIncomingRequestCount);
                }

                if (aMQueueEdited.MaxCount < 1)
                {
                    _logger.LogWarning($"{nameof(UpdateAMQueueAsync)} - Invalid MaxCount - QueueId: {aMQueueEdited.Id}, Value: {aMQueueEdited.MaxCount}");
                    throw aMQueueExceptionFactory.InvalidMaxCount(aMQueueEdited.MaxCount);
                }

                if (aMQueueEdited.MaxTime < 1)
                {
                    _logger.LogWarning($"{nameof(UpdateAMQueueAsync)} - Invalid MaxTime - QueueId: {aMQueueEdited.Id}, Value: {aMQueueEdited.MaxTime}");
                    throw aMQueueExceptionFactory.InvalidMaxTime(aMQueueEdited.MaxTime);
                }

                _logger.LogInformation($"Original before update properties aMQueue : {aMQueue?.ToSafeJson()}");

                aMQueue.InBondQueueName = aMQueueEdited.InBondQueueName;
                aMQueue.OutBondQueueName = aMQueueEdited.OutBondQueueName;
                aMQueue.InEndPointAddress = aMQueueEdited.InEndPointAddress;
                aMQueue.OutEndPointAddress = aMQueueEdited.OutEndPointAddress;
                aMQueue.CorrellationName = aMQueueEdited.CorrellationName;
                aMQueue.ConcurrentConsumerCount = aMQueueEdited.ConcurrentConsumerCount;
                aMQueue.Enabled = aMQueueEdited.Enabled;
                aMQueue.InUserName = aMQueueEdited.InUserName;
                aMQueue.InPassword = aMQueueEdited.InPassword;
                aMQueue.OutUserName = aMQueueEdited.OutUserName;
                aMQueue.OutPassword = aMQueueEdited.OutPassword;
                aMQueue.MsgDeliveryMode = aMQueueEdited.MsgDeliveryMode;
                aMQueue.AcknowledgementMode = aMQueueEdited.AcknowledgementMode;
                aMQueue.AcknowledgementStrategy = aMQueueEdited.AcknowledgementStrategy;
                aMQueue.MaxIncomingRequestCount = aMQueueEdited.MaxIncomingRequestCount;
                aMQueue.MaxIncomingRequestCheckingInterval = aMQueueEdited.MaxIncomingRequestCheckingInterval;
                aMQueue.IsBatch = aMQueueEdited.IsBatch;
                aMQueue.MaxCount = aMQueueEdited.MaxCount;
                aMQueue.MaxTime = aMQueueEdited.MaxTime;
                aMQueue.LastModifiedDate = DateTime.Now;
                aMQueue.EnableDlqConsumer = aMQueueEdited.EnableDlqConsumer;
                aMQueue.EnableCheckingDuplicateMsg = aMQueueEdited.EnableCheckingDuplicateMsg;
                aMQueue.DuplicateMsgCheckingInterval = aMQueueEdited.DuplicateMsgCheckingInterval;
                aMQueue.ExecutorZone = aMQueueEdited.ExecutorZone;

                await context.SaveChangesAsync(true);

                _logger.LogInformation($"{nameof(UpdateAMQueueAsync)} completed successfully - QueueId: {aMQueue.Id}, InBondQueueName: {aMQueue.InBondQueueName}, OutBondQueueName: {aMQueue.OutBondQueueName}, Enabled: {aMQueue.Enabled}");

                return aMQueue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(UpdateAMQueueAsync)} failed - QueueId: {aMQueueEdited?.Id}");
                throw;
            }
        }


        public async Task DeleteAMQueueAsync(Guid aMQueueId)
        {
            _logger.LogInformation($"{nameof(DeleteAMQueueAsync)} started - QueueId: {aMQueueId}");

            try
            {
                AMQueue aMQueue = await context.AMQueues
                  .FirstOrDefaultAsync(m => m.Id == aMQueueId);

                if (aMQueue == null)
                {
                    _logger.LogWarning($"{nameof(DeleteAMQueueAsync)} - AMQueue not found - QueueId: {aMQueueId}");
                    throw aMQueueExceptionFactory.AMQueueNotFound(aMQueueId);
                }

                _logger.LogInformation($"{nameof(DeleteAMQueueAsync)} - AMQueue found, attempting to delete - aMQueue : {aMQueue.ToSafeJson()}");

                context.AMQueues.Remove(aMQueue);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"{nameof(DeleteAMQueueAsync)} completed successfully - QueueId: {aMQueueId}, InBondQueueName: {aMQueue.InBondQueueName}, OutBondQueueName: {aMQueue.OutBondQueueName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(DeleteAMQueueAsync)} failed - QueueId: {aMQueueId}");
                throw aMQueueExceptionFactory.InvalidAMQueueDelete(aMQueueId, ex);
            }
        }

        public async Task<bool> BulkUpdateEnabledAsync(IEnumerable<Guid> ids, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"{nameof(BulkUpdateEnabledAsync)} started - , Enabled: {enabled}, ids : {ids?.ToSafeJson()}");

            try
            {
                if (!ids.Any())
                {
                    _logger.LogWarning($"{nameof(BulkUpdateEnabledAsync)} - No IDs provided for bulk update");
                    return false;
                }

                var result = await _bulkUpdateFieldService.UpdateAsync<AMQueue, Guid, bool>(context, ids, enabled,
                    x => x.Id, x => x.Enabled, cancellationToken: cancellationToken);

                _logger.LogInformation($"{nameof(BulkUpdateEnabledAsync)} completed successfully , Enabled: {enabled}, Result: {result}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(BulkUpdateEnabledAsync)} failed , Enabled: {enabled}");
                throw;
            }
        }

        //public async Task AddNodeAsync(Guid aMQueueId, IEnumerable<int> nodes)
        //{
        //    AMQueue aMQueue = await context.AMQueues
        //       .FirstOrDefaultAsync(m => m.Id == aMQueueId);

        //    if (aMQueue == null)
        //        throw aMQueueExceptionFactory.AMQueueNotFound(aMQueueId);


        //    await context.SaveChangesAsync(true);
        //}

        //public async Task<int[]> GetNodeListAsync(Guid aMQueueId)
        //{
        //    var aMQueue = await context.AMQueueNodes
        //                               .Where(m => m.AMQueueId == aMQueueId)
        //                               .Select(s => s.NodeId)
        //                               .ToArrayAsync();

        //    if (aMQueue.Count() == 0)
        //        throw aMQueueExceptionFactory.AMQueueNotFound(aMQueueId);

        //    return aMQueue;
        //}
    }
}