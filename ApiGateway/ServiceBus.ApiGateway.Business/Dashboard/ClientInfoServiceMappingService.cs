using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ClientInfoServiceMappingService : IClientInfoServiceMappingService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IClientInfoServiceMappingExceptionFactory _clientInfoServiceMappingExceptionFactory;
        private readonly ILogger<ClientInfoServiceMappingService> _logger;

        public ClientInfoServiceMappingService(BaseContext context, IDashboardCacheService cacheService, IClientInfoServiceMappingExceptionFactory cientInfoServiceMappingExceptionFactory, ILogger<ClientInfoServiceMappingService> logger)
        {
            this.context = context;
            this.cacheService = cacheService;
            _clientInfoServiceMappingExceptionFactory = cientInfoServiceMappingExceptionFactory;
            _logger = logger;

        }

        public async Task AddClientInfoServiceMappingAsync(ClientInfoServiceMapping clientInfoServiceMapping)
        {
            _logger.LogInformation($"Starting AddClientInfoServiceMappingAsync . clientInfoServiceMapping : {clientInfoServiceMapping?.ToSafeJson()} ");

            var prevRecord = await context.ClientInfoServiceMapping
                            .FirstOrDefaultAsync(s => s.EsbApiId == clientInfoServiceMapping.EsbApiId ||
                                            s.ClientInfoServiceId == clientInfoServiceMapping.ClientInfoServiceId);

            if (prevRecord != null)
            {
                _logger.LogWarning("Duplicate ClientInfoServiceMapping detected: EsbApiId: {EsbApiId}, ClientInfoServiceId: {ClientInfoServiceId}",
                    prevRecord.EsbApiId, prevRecord.ClientInfoServiceId);
                throw _clientInfoServiceMappingExceptionFactory.DuplicateForInput(prevRecord);
            }
            context.ClientInfoServiceMapping.Add(clientInfoServiceMapping);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("ClientInfoServiceMapping added successfully: Id: {Id}, EsbApiId: {EsbApiId}, ClientInfoServiceId: {ClientInfoServiceId}",
                    clientInfoServiceMapping.Id, clientInfoServiceMapping.EsbApiId, clientInfoServiceMapping.ClientInfoServiceId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding ClientInfoServiceMapping: EsbApiId: {EsbApiId}", clientInfoServiceMapping?.EsbApiId);
                throw;
            }

        }

        public async Task DeleteClientInfoServiceMappingAsync(int clientInfoServiceMappingId)
        {
            _logger.LogInformation("Starting DeleteClientInfoServiceMappingAsync: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);

            ClientInfoServiceMapping clientInfoServiceMapping = await GetClientInfoServiceMappingAsync(clientInfoServiceMappingId);

            if (clientInfoServiceMapping == null)
            {
                _logger.LogWarning("ClientInfoServiceMapping not found for deletion: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);
                throw _clientInfoServiceMappingExceptionFactory.ClientInfoServiceMappingNotFound(clientInfoServiceMappingId);
            }

            _logger.LogInformation("ClientInfoServiceMapping found for deletion: Id: {Id}, EsbApiId: {EsbApiId}, ClientInfoServiceId: {ClientInfoServiceId}",
                clientInfoServiceMappingId, clientInfoServiceMapping.EsbApiId, clientInfoServiceMapping.ClientInfoServiceId);

            context.ClientInfoServiceMapping.Remove(clientInfoServiceMapping);

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("ClientInfoServiceMapping deleted successfully: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError while deleting ClientInfoServiceMapping: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);
                throw;
            }
            finally
            {
                await cacheService.RemoveClientInfoServiceAsync(clientInfoServiceMappingId.ToString());
            }

        }

        public async Task<List<ClientInfoServiceMappingApis>> GetClientInfoServiceMappingsAsync()
        {
            _logger.LogInformation("Starting GetClientInfoServiceMappingsAsync");

            //return context
            //    .ClientInfoServiceMapping
            //    .ToListAsync();

            return await context
                .ClientInfoServiceMapping
                .Join(context.ModuleApis, x => x.EsbApiId, y => y.Id.ToString(), (x, y) => new { ClientInfoServiceMapping = x, ModuleApis = y })
                .Select(x => new ClientInfoServiceMappingApis
                {
                    Id = x.ClientInfoServiceMapping.Id,
                    EsbApiId = x.ClientInfoServiceMapping.EsbApiId,
                    ClientInfoServiceId = x.ClientInfoServiceMapping.ClientInfoServiceId,
                    ModuleName = x.ModuleApis.Module.Name,
                    ApiName = x.ModuleApis.ApiName,
                    OperationId = x.ModuleApis.OperationId
                }).ToListAsync();

        }

        public async Task<ClientInfoServiceMapping> GetClientInfoServiceMappingAsync(int clientInfoServiceMappingId)
        {
            _logger.LogInformation("Starting GetClientInfoServiceMappingAsync: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);

            ClientInfoServiceMapping clientInfoServiceMapping = await context.ClientInfoServiceMapping
                .FirstOrDefaultAsync(c => c.Id == clientInfoServiceMappingId);

            if (clientInfoServiceMapping == null)
            {
                _logger.LogWarning("ClientInfoServiceMapping not found: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);
                throw _clientInfoServiceMappingExceptionFactory.ClientInfoServiceMappingNotFound(clientInfoServiceMappingId);
            }

            _logger.LogInformation("ClientInfoServiceMapping found: Id: {Id}, EsbApiId: {EsbApiId}, ClientInfoServiceId: {ClientInfoServiceId}",
                clientInfoServiceMappingId, clientInfoServiceMapping.EsbApiId, clientInfoServiceMapping.ClientInfoServiceId);

            return clientInfoServiceMapping;
        }

        public async Task<ClientInfoServiceMapping> GetClientInfoServiceMappingByClientInfoServiceIdAsync(string clientInfoServiceId)
        {
            _logger.LogInformation("Starting GetClientInfoServiceMappingByClientInfoServiceIdAsync: clientInfoServiceId: {ClientInfoServiceId}", clientInfoServiceId);

            ClientInfoServiceMapping clientInfoServiceMapping = await context.ClientInfoServiceMapping
                .FirstOrDefaultAsync(c => c.ClientInfoServiceId == clientInfoServiceId);

            _logger.LogInformation("GetClientInfoServiceMappingByClientInfoServiceIdAsync completed: clientInfoServiceId: {ClientInfoServiceId}",
                clientInfoServiceId);

            return clientInfoServiceMapping;
        }

        public async Task<ClientInfoServiceMapping> UpdateClientInfoServiceMapping(int clientInfoServiceMappingId, string clientInfoServiceId)
        {
            _logger.LogInformation("Starting UpdateClientInfoServiceMapping: clientInfoServiceMappingId: {ClientInfoServiceMappingId}, clientInfoServiceId: {ClientInfoServiceId}",
                clientInfoServiceMappingId, clientInfoServiceId);

            ClientInfoServiceMapping clientInfoServiceMapping = await context.ClientInfoServiceMapping.FirstOrDefaultAsync(c => c.Id == clientInfoServiceMappingId);

            if (clientInfoServiceMapping == null)
            {
                _logger.LogWarning("ClientInfoServiceMapping not found for update: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);
                throw _clientInfoServiceMappingExceptionFactory.ClientInfoServiceMappingNotFound(clientInfoServiceMappingId);
            }

            _logger.LogInformation("ClientInfoServiceMapping found for update: Id: {Id}, CurrentClientInfoServiceId: {CurrentClientInfoServiceId}",
                clientInfoServiceMappingId, clientInfoServiceMapping.ClientInfoServiceId);

            var prevRecord = await context.ClientInfoServiceMapping
                            .FirstOrDefaultAsync(s => s.Id != clientInfoServiceMapping.Id &&
                                                 (s.EsbApiId == clientInfoServiceMapping.EsbApiId ||
                                                 s.ClientInfoServiceId == clientInfoServiceId));

            if (prevRecord != null)
            {
                _logger.LogWarning("Duplicate ClientInfoServiceMapping detected during update: EsbApiId: {EsbApiId}, ClientInfoServiceId: {ClientInfoServiceId}",
                    prevRecord.EsbApiId, prevRecord.ClientInfoServiceId);
                throw _clientInfoServiceMappingExceptionFactory.DuplicateForInput(prevRecord);
            }

            clientInfoServiceMapping.ClientInfoServiceId = clientInfoServiceId;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("ClientInfoServiceMapping updated successfully: clientInfoServiceMappingId: {ClientInfoServiceMappingId}, clientInfoServiceId: {ClientInfoServiceId}",
                    clientInfoServiceMappingId, clientInfoServiceId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError while updating ClientInfoServiceMapping: clientInfoServiceMappingId: {ClientInfoServiceMappingId}", clientInfoServiceMappingId);
                throw;
            }
            finally
            {
                await cacheService.RemoveClientInfoServiceAsync(clientInfoServiceMappingId.ToString());
            }
            return clientInfoServiceMapping;
        }

    }
}