using System;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ScopeService : IScopeService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IScopeExceptionFactory scopeExceptionFactory;
        private readonly IOAuthService oAuthService;
        private readonly ILogger _logger;

        public ScopeService(BaseContext context, IDashboardCacheService cacheService,
            IScopeExceptionFactory scopeExceptionFactory,
            IOAuthService oAuthService,
            ILogger<ScopeService> logger)
        {
            this.context = context;
            this.cacheService = cacheService;
            this.scopeExceptionFactory = scopeExceptionFactory;
            this.oAuthService = oAuthService;
            _logger = logger;
        }

        public async Task<List<Scope>> GetScopesAsync()
        {
            _logger.LogInformation("GetScopesAsync Started");
            return await context
                .Scope
                .ToListAsync();
        }

        public async Task AddScopeAsync(Scope scope)
        {
            _logger.LogInformation($"Starting AddScopeAsync. scope : {scope?.ToSafeJson()}");
            try
            {
                var prevRecord = await context.Scope
                    .FirstOrDefaultAsync(s => s.Name == scope.Name);

                if (prevRecord != null)
                {
                    _logger.LogWarning("Duplicate Scope detected: Name: {Name}", scope?.Name);
                    throw scopeExceptionFactory.DuplicateForInput(prevRecord);
                }

                var oAuthTokenResponse = await oAuthService.GetAccessTokenAsync();
                _logger.LogInformation($"Get Token response:  {oAuthTokenResponse.ToSafeJson()}");

                if (!oAuthTokenResponse.IsSucceed || string.IsNullOrEmpty(oAuthTokenResponse.ResultData))
                    throw scopeExceptionFactory.OAuthServerError(prevRecord);

                var newScope = new OAuthScopeCreateModel()
                {
                    Token = oAuthTokenResponse.ResultData,
                    Name = scope.Name,
                    Description = scope.Description
                };

                var oAuthAddScopeResponse = await oAuthService.AddScopeAsync(newScope);
                _logger.LogInformation($"add scope response:  {oAuthAddScopeResponse.ToSafeJson()}");

                if (!oAuthAddScopeResponse.IsSucceed)
                {
                    _logger.LogError("OAuth AddScope failed: Name: {Name}", scope?.Name);
                    throw scopeExceptionFactory.OAuthServerError(prevRecord);
                }

                context.Scope.Add(scope);
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Scope added successfully: Id: {Id}, Name: {Name}", scope.Id, scope.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding Scope: Name: {Name}", scope?.Name);
                throw;
            }
        }

        public async Task DeleteScopeAsync(int scopeId)
        {
            _logger.LogInformation("Starting DeleteScopeAsync: scopeId: {ScopeId}", scopeId);

            Scope scope = await GetScopeAsync(scopeId);

            if (scope == null)
            {
                _logger.LogWarning("Scope not found for deletion: scopeId: {ScopeId}", scopeId);
                throw scopeExceptionFactory.ScopeNotFound(scopeId);
            }

            _logger.LogInformation($"Scope found for deletion: scope : {scope.ToSafeJson()}");

            var scopeModuleApis = await GetScopeModuleApisAsync(scopeId);

            if (scopeModuleApis.Count > 0)
            {
                _logger.LogWarning("Cannot delete Scope with existing ModuleApis: scopeId: {ScopeId}, ModuleApisCount: {Count}", scopeId, scopeModuleApis.Count);
                throw scopeExceptionFactory.InvalidScopeDelete(scope.Name, scopeId);
            }

            context.Scope.Remove(scope);

            var resultDeleted = await context.SaveChangesAsync(true) > 0;
            _logger.LogInformation("Scope deleted from database: scopeId: {ScopeId}, Result: {Result}", scopeId, resultDeleted);

            var oAuthTokenResponse = await oAuthService.GetAccessTokenAsync();
            if (oAuthTokenResponse.IsSucceed && !string.IsNullOrEmpty(oAuthTokenResponse.ResultData))
            {
                var oAuthScopeDeleteModel = new OAuthScopeDeleteModel()
                {
                    Token = oAuthTokenResponse.ResultData,
                    Name = scope.Name,
                };

                var oAuthResponseModel = await oAuthService.DeleteScopeAsync(oAuthScopeDeleteModel);
                _logger.LogInformation("OAuth Scope deletion completed: Name: {Name}, Result: {Result}", scope.Name, oAuthResponseModel?.IsSucceed);
            }
            else
            {
                _logger.LogWarning("Could not delete Scope from OAuth server: scopeId: {ScopeId}", scopeId);
            }
        }

        public async Task<Scope> GetScopeAsync(int scopeId)
        {
            _logger.LogInformation("Starting GetScopeAsync: scopeId: {ScopeId}", scopeId);

            Scope scope = await context
                .Scope
                .Include(a=>a.ScopeModuleApis)
                .FirstOrDefaultAsync(c => c.Id == scopeId);

            if (scope == null)
            {
                _logger.LogWarning("Scope not found: scopeId: {ScopeId}", scopeId);
                throw scopeExceptionFactory.ScopeNotFound(scopeId);
            }

            _logger.LogInformation("Scope found: Id: {Id}, Name: {Name}", scopeId, scope.Name);
            return scope;
        }

        public async Task<Scope> UpdateScopeAsync(Scope scope)
        {
            _logger.LogInformation($"Starting UpdateScopeAsync. scope : {scope?.ToSafeJson()}");

            Scope _scope = await context.Scope
                .Include(a => a.ScopeModuleApis)
                .FirstOrDefaultAsync(c => c.Id == scope.Id);

            if (scope == null)
            {
                _logger.LogWarning($"Scope not found for update: Id: {scope?.Id}");
                throw scopeExceptionFactory.ScopeNotFound(scope.Id);
            }

            _logger.LogInformation($"Scope found for update. scope : {_scope.ToSafeJson()}");

            var duplicated = await context.Scope
                .FirstOrDefaultAsync(s => s.Id != scope.Id &&
                                     s.Name == scope.Name);

            if (duplicated != null)
            {
                _logger.LogWarning("Duplicate Scope Name detected during update: Name: {Name}", scope.Name);
                throw scopeExceptionFactory.DuplicateForInput(duplicated);
            }


            _scope.Name = scope.Name;
            _scope.Description = scope.Description;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Scope updated successfully: Id: {Id}, Name: {Name}", scope.Id, scope.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError while updating Scope: Id: {Id}", scope?.Id);
                throw;
            }
            finally
            {
                foreach (var item in _scope.ScopeModuleApis)
                    cacheService.RemoveScopeApi(item.Scope.Name, item.ModuleApiId);
            }

            return _scope;
        }


        public async Task AddScopeModuleApiAsync(ScopeModuleApi scopeModuleApi)
        {
            _logger.LogInformation($"Starting AddScopeModuleApiAsync. scopeModuleApi : {scopeModuleApi?.ToSafeJson()}");

            var scope = await context.Scope
                .FirstOrDefaultAsync(s => s.Id == scopeModuleApi.ScopeId);
            if (scope == null)
            {
                _logger.LogWarning($"Scope not found: ScopeId: {scopeModuleApi?.ScopeId}");
                throw scopeExceptionFactory.ScopeNotFound(scopeModuleApi.ScopeId);
            }

            var moduleApi = await context.ModuleApis
              .FirstOrDefaultAsync(s => s.Id == scopeModuleApi.ModuleApiId);
            if (moduleApi == null)
            {
                _logger.LogWarning("ModuleApi not found: ModuleApiId: {ModuleApiId}", scopeModuleApi?.ModuleApiId);
                throw scopeExceptionFactory.ModuleApiNotFound(scopeModuleApi.ModuleApiId);
            }

            var prevRecord = await context.ScopeModuleApis
                .FirstOrDefaultAsync(s => s.ScopeId == scopeModuleApi.ScopeId &&
                                          s.ModuleApiId == scopeModuleApi.ModuleApiId);

            if (prevRecord != null)
            {
                _logger.LogWarning("Duplicate ScopeModuleApi detected.");
                throw scopeExceptionFactory.DuplicateForInput(prevRecord);
            }

            context.ScopeModuleApis.Add(scopeModuleApi);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("ScopeModuleApi added successfully: Id: {Id}, ScopeId: {ScopeId}, ModuleApiId: {ModuleApiId}",
                    scopeModuleApi.Id, scopeModuleApi.ScopeId, scopeModuleApi.ModuleApiId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding ScopeModuleApi: ScopeId: {ScopeId}, ModuleApiId: {ModuleApiId}",
                    scopeModuleApi?.ScopeId, scopeModuleApi?.ModuleApiId);
                throw;
            }
        }
        public async Task<ScopeModuleApi> GetScopeModuleApiAsync(int scopeModuleApiId)
        {
            _logger.LogInformation("Starting GetScopeModuleApiAsync: scopeModuleApiId: {ScopeModuleApiId}", scopeModuleApiId);

            ScopeModuleApi scopeModuleApi = await context.ScopeModuleApis
                .Include(s => s.Scope)
                .Include(s => s.ModuleApi)
                .Include(s => s.ModuleApi.Module)
                .FirstOrDefaultAsync(c => c.Id == scopeModuleApiId);

            if (scopeModuleApi == null)
            {
                _logger.LogWarning("ScopeModuleApi not found: scopeModuleApiId: {ScopeModuleApiId}", scopeModuleApiId);
                throw scopeExceptionFactory.ScopeModuleApiNotFound(scopeModuleApiId);
            }

            _logger.LogInformation("ScopeModuleApi found: Id: {Id}, ScopeId: {ScopeId}, ModuleApiId: {ModuleApiId}",
                scopeModuleApiId, scopeModuleApi.ScopeId, scopeModuleApi.ModuleApiId);

            return scopeModuleApi;
        }


        public async Task DeleteScopeModuleApiAsync(int scopeModuleApiId)
        {
            _logger.LogInformation("Starting DeleteScopeModuleApiAsync: scopeModuleApiId: {ScopeModuleApiId}", scopeModuleApiId);

            ScopeModuleApi scopeModuleApi = await GetScopeModuleApiAsync(scopeModuleApiId);

            if (scopeModuleApi == null)
            {
                _logger.LogWarning("ScopeModuleApi not found for deletion: scopeModuleApiId: {ScopeModuleApiId}", scopeModuleApiId);
                throw scopeExceptionFactory.ScopeNotFound(scopeModuleApiId);
            }

            _logger.LogInformation("ScopeModuleApi found for deletion: Id: {Id}, ScopeId: {ScopeId}, ModuleApiId: {ModuleApiId}",
                scopeModuleApiId, scopeModuleApi.ScopeId, scopeModuleApi.ModuleApiId);

            context.ScopeModuleApis.Remove(scopeModuleApi);


            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("ScopeModuleApi deleted successfully: scopeModuleApiId: {ScopeModuleApiId}", scopeModuleApiId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError while deleting ScopeModuleApi: scopeModuleApiId: {ScopeModuleApiId}", scopeModuleApiId);
                throw;
            }
            finally
            {
                await cacheService.RemoveScopeApi(scopeModuleApi.Scope.Name, scopeModuleApi.ModuleApiId);
            }
        }

        public async Task<List<ScopeModuleApi>> GetScopeModuleApisAsync(int scopeId)
        {
            _logger.LogInformation("Starting GetScopeModuleApisAsync: scopeId: {ScopeId}", scopeId);
            return await context
                .ScopeModuleApis.Where(s => s.ScopeId == scopeId)
                .Include(s => s.Scope)
                .Include(s => s.ModuleApi)
                .Include(s => s.ModuleApi.Module)
                .ToListAsync();
        }

        //public Task<List<ScopeModuleApi>> GetScopeModuleApisAsync()
        //{
        //    return context
        //        .ScopeModuleApis
        //        .Include(s => s.Scope)
        //        .Include(s => s.ModuleApi)
        //        .Include(s => s.ModuleApi.Module)
        //        .ToListAsync();
        //}


    }
}