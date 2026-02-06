using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class QueueExecutorZoneService : IQueueExecutorZoneService
    {
        private readonly BaseContext context;
        private readonly ILogger<QueueExecutorZoneService> _logger;

        public QueueExecutorZoneService(BaseContext context,
            ILogger<QueueExecutorZoneService> logger)
        {
            this.context = context;
            _logger = logger;
        }

        public async Task<ExecutorZone> AddAsync(string queuName)
        {
            _logger.LogInformation($"{nameof(AddAsync)} started - queuName: {queuName}");

            try
            {
                queuName = QueueExecutorZoneManager.Deserialize(queuName).Serialize();
                var executorZoneList = await GetListAsync();
                if (executorZoneList.Any(m => m.QueueName.ToLower() == queuName.ToLower()))
                    throw new EntityException($"Duplicate ExecutorZone ({queuName})", $"زون تکراری ({queuName})", typeof(ExecutorZone));

                var entity = new ExecutorZone() { QueueName = queuName, IsProxyZone = true };

                var splitedQueueName = queuName.Split('_');
                if (splitedQueueName.Length > 1)
                {
                    if (!executorZoneList.Any(m => m.QueueName.ToLower() == splitedQueueName[0].ToLower()))
                        throw new EntityException($"ExecutorZone Not Found({splitedQueueName[0]})", $"زون مورد نظر جهت افزودن صف یافت نشد ({splitedQueueName[0]})", typeof(ExecutorZone));

                    entity.IsProxyZone = false;
                }

                context.Add(entity);
                await context.SaveChangesAsync();

                _logger.LogInformation($"{nameof(AddAsync)} completed successfully - Id: {entity.Id}, QueueName: {entity.QueueName}, IsProxyZone: {entity.IsProxyZone}");

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddAsync)} failed - QueueName: {queuName}");
                throw;
            }
        }

        public async Task<List<ExecutorZone>> GetListAsync()
        {
            _logger.LogInformation($"{nameof(GetListAsync)} started");

            try
            {
                var result = await context.ExecutorZones.ToListAsync();

                if (result != null && result.Any())
                    _logger.LogInformation($"{nameof(GetListAsync)} completed successfully - Count: {result.Count}");
                else
                    _logger.LogInformation($"{nameof(GetListAsync)} finished successfully without any fetched data.");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetListAsync)} failed");
                throw;
            }
        }

        public async Task RemoveAsync(int id)
        {
            _logger.LogInformation($"{nameof(RemoveAsync)} started - Id: {id}");

            try
            {
                var entity = await GetExecutorZone(id);

                _logger.LogInformation($"{nameof(RemoveAsync)} . entity : {entity?.ToSafeJson()}");

                context.ExecutorZones.Remove(entity);
                await context.SaveChangesAsync();

                _logger.LogInformation($"{nameof(RemoveAsync)} completed successfully - Id: {id}, QueueName: {entity.QueueName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(RemoveAsync)} failed - Id: {id}");
                throw;
            }
        }

        public async Task<ExecutorZone> UpdateAsync(int id, string queuName)
        {
            _logger.LogInformation($"{nameof(UpdateAsync)} started - Id: {id}, QueueName: {queuName}");

            try
            {
                var entity = await GetExecutorZone(id);
                queuName = QueueExecutorZoneManager.Deserialize(queuName).Serialize();

                _logger.LogInformation($"Original before update properties . entity : {entity?.ToSafeJson()}");

                var executorZoneList = await GetListAsync();
                if (executorZoneList.Any(m => m.QueueName.ToLower() == queuName.ToLower() && m.Id != id))
                    throw new EntityException($"Duplicate ExecutorZone ({queuName})", $"زون تکراری ({queuName})", typeof(ExecutorZone));

            //var entity = new ExecutorZone() { QueueName = queuName, IsProxyZone = true };
                entity.QueueName = queuName;

                var splitedQueueName = queuName.Split('_');
                if (splitedQueueName.Length > 1)
                {
                    if (!executorZoneList.Any(m => m.QueueName.ToLower() == splitedQueueName[0].ToLower()))
                        throw new EntityException($"ExecutorZone Not Found({splitedQueueName[0]})", $"زون مورد نظر جهت افزودن صف یافت نشد ({splitedQueueName[0]})", typeof(ExecutorZone));

                    entity.IsProxyZone = false;
                }

                context.ExecutorZones.Update(entity);
                await context.SaveChangesAsync();

                _logger.LogInformation($"{nameof(UpdateAsync)} completed successfully .");

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(UpdateAsync)} failed - Id: {id}, QueueName: {queuName}");
                throw;
            }
        }

        private async Task<ExecutorZone> GetExecutorZone(int id)
        {
            var entity = await context.ExecutorZones.FindAsync(id);
            if (entity == null)
                throw new EntityNotFoundException($"ExecutorZone not found by id: {id} ", typeof(ExecutorZone), id.ToString());

            return entity;
        }
    }
}
