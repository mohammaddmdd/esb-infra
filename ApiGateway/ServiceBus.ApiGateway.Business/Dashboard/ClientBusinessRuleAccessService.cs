using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ClientBusinessRuleAccessService : IClientBusinessRuleAccessService
    {
        private readonly BaseContext context;
        private readonly IClientBusinessRuleAccessExceptionFactory _clientBusinessRuleAccessExceptionFactory;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly ILogger<ClientBusinessRuleAccessService> _logger;

        public ClientBusinessRuleAccessService(BaseContext context,
            IClientBusinessRuleAccessExceptionFactory clientBusinessRuleAccessExceptionFactory,
            IDashboardCacheService cacheService, IMapper mapper, ILogger<ClientBusinessRuleAccessService> logger)
        {
            this.context = context;
            _clientBusinessRuleAccessExceptionFactory = clientBusinessRuleAccessExceptionFactory;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ClientBusinessRuleAccess>> GetClientBusinessRuleAccessListAsync(int parentId)
        {
            _logger.LogInformation($"{nameof(GetClientBusinessRuleAccessListAsync)} started - ParentId: {parentId}");

            try
            {
                IQueryable<ClientBusinessRuleAccess> query = context.ClientBusinessRuleAccesses
                    .Include(c => c.Child)
                    .Include(c => c.Child.Customer)
                    .Where(c => c.ParentId == parentId);

                var result = await query.ToListAsync();

                if (result != null && result.Any())
                    _logger.LogInformation($"{nameof(GetClientBusinessRuleAccessListAsync)} completed successfully - ParentId: {parentId}, Count: {result.Count}");
                else
                    _logger.LogInformation($"{nameof(GetClientBusinessRuleAccessListAsync)} finished successfully without any fetched data - ParentId: {parentId}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetClientBusinessRuleAccessListAsync)} failed - ParentId: {parentId}");
                throw;
            }
        }

        public async Task<ClientBusinessRuleAccess> AddClientBusinessRuleAccessAsync(ClientBusinessRuleAccess clientBusinessRuleAccess)
        {
            _logger.LogInformation($"{nameof(AddClientBusinessRuleAccessAsync)} started . clientBusinessRuleAccess : {clientBusinessRuleAccess?.ToSafeJson()}");

            try
            {
                if (await context.Clients.FirstOrDefaultAsync(a => a.Id == clientBusinessRuleAccess.ParentId) == null)
                    throw _clientBusinessRuleAccessExceptionFactory.ClientNotFound(clientBusinessRuleAccess.ParentId.Value);

                if (await context.Clients.FirstOrDefaultAsync(a => a.Id == clientBusinessRuleAccess.ChildId) == null)
                    throw _clientBusinessRuleAccessExceptionFactory.ClientNotFound(clientBusinessRuleAccess.ChildId.Value);

                if (await context.ClientBusinessRuleAccesses.AnyAsync(a => a.ParentId == clientBusinessRuleAccess.ParentId && a.ChildId == clientBusinessRuleAccess.ChildId))
                    throw _clientBusinessRuleAccessExceptionFactory.DuplicateForInput(clientBusinessRuleAccess);

                context.ClientBusinessRuleAccesses.Add(clientBusinessRuleAccess);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"{nameof(AddClientBusinessRuleAccessAsync)} completed successfully - Id: {clientBusinessRuleAccess.Id}, ParentId: {clientBusinessRuleAccess.ParentId}, ChildId: {clientBusinessRuleAccess.ChildId}");

                return clientBusinessRuleAccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddClientBusinessRuleAccessAsync)} failed - ParentId: {clientBusinessRuleAccess?.ParentId}, ChildId: {clientBusinessRuleAccess?.ChildId}");
                throw _clientBusinessRuleAccessExceptionFactory.InsertClientBusinessRuleAccessError(clientBusinessRuleAccess.ParentId + "_" + clientBusinessRuleAccess.ChildId, clientBusinessRuleAccess.Id, ex.InnerException?.ToString());
            }

        }

        public async Task DeleteClientBusinessRuleAccessAsync(Guid id)
        {
            _logger.LogInformation($"{nameof(DeleteClientBusinessRuleAccessAsync)} started - Id: {id}");

            try
            {
                var clientBusinessRuleAccess = await context.ClientBusinessRuleAccesses
                  .FirstOrDefaultAsync(m => m.Id == id);

                if (clientBusinessRuleAccess == null)
                   throw _clientBusinessRuleAccessExceptionFactory.ClientBusinessRuleAccessNotFound(id);
                
                _logger.LogInformation($"{nameof(DeleteClientBusinessRuleAccessAsync)} - ClientBusinessRuleAccess found. clientBusinessRuleAccess : {clientBusinessRuleAccess.ToSafeJson()}");

                context.ClientBusinessRuleAccesses.Remove(clientBusinessRuleAccess);
                await context.SaveChangesAsync(true);
                //await cacheService.RemoveClientBusinessRuleAccessAsync(id);

                _logger.LogInformation($"{nameof(DeleteClientBusinessRuleAccessAsync)} completed successfully - Id: {id}");
            }
            catch (Exception ex)
            {
                throw _clientBusinessRuleAccessExceptionFactory.InvalidClientBusinessRuleAccessDelete(id, ex);
            }
        }

        public async Task<ClientBusinessRuleAccess> UpdateClientBusinessRuleAccessAsync(ClientBusinessRuleAccess model)
        {
            _logger.LogInformation($"{nameof(UpdateClientBusinessRuleAccessAsync)} started . model : {model?.ToSafeJson()}");

            try
            {
                var clientBusinessRuleAccess = await context.ClientBusinessRuleAccesses.FirstOrDefaultAsync(a => a.Id == model.Id);

                if (clientBusinessRuleAccess == null)
                    throw _clientBusinessRuleAccessExceptionFactory.ClientBusinessRuleAccessNotFound(model.Id);

                _logger.LogInformation($"Original before update properties . clientBusinessRuleAccess : {clientBusinessRuleAccess.ToSafeJson()}");

                clientBusinessRuleAccess.CanCreate = model.CanCreate;
                clientBusinessRuleAccess.CanRead = model.CanRead;
                clientBusinessRuleAccess.CanUpdate = model.CanUpdate;
                clientBusinessRuleAccess.CanUpdateMetaData = model.CanUpdateMetaData;
                clientBusinessRuleAccess.CanDelete = model.CanDelete;

                await context.SaveChangesAsync(true);

                //if (resultUpdated)
                //await cacheService.RemoveClientBusinessRuleAccessAsync(clientBusinessRuleAccess.Id);

                _logger.LogInformation($"{nameof(UpdateClientBusinessRuleAccessAsync)} completed successfully - Id: {clientBusinessRuleAccess.Id}, CanCreate: {clientBusinessRuleAccess.CanCreate}, CanRead: {clientBusinessRuleAccess.CanRead}, CanUpdate: {clientBusinessRuleAccess.CanUpdate}, CanDelete: {clientBusinessRuleAccess.CanDelete}");

                return clientBusinessRuleAccess;
            }
            catch (Exception ex)
            {
                throw _clientBusinessRuleAccessExceptionFactory.InsertClientBusinessRuleAccessError(model?.ParentId + "_" + model?.ChildId, model.Id, ex.InnerException?.ToString());
            }

        }
    }
}
