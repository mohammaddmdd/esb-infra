using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IScopeService
    {
        Task<List<Scope>> GetScopesAsync();
        Task AddScopeAsync(Scope scope);
        Task<Scope> UpdateScopeAsync(Scope scope);
        Task DeleteScopeAsync(int scopeId);
        Task<Scope> GetScopeAsync(int scopeId);
        Task<List<ScopeModuleApi>> GetScopeModuleApisAsync(int scopeId);
        Task AddScopeModuleApiAsync(ScopeModuleApi scopeModuleApi);
        Task DeleteScopeModuleApiAsync(int scopeModuleApiId);
        Task<ScopeModuleApi> GetScopeModuleApiAsync(int scopeModuleApiId);

    }
}