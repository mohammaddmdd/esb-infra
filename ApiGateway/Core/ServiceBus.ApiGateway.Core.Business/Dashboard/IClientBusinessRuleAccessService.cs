using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IClientBusinessRuleAccessService
    {
        Task<List<ClientBusinessRuleAccess>> GetClientBusinessRuleAccessListAsync(int parentId);
        Task<ClientBusinessRuleAccess> AddClientBusinessRuleAccessAsync(ClientBusinessRuleAccess model);
        Task<ClientBusinessRuleAccess> UpdateClientBusinessRuleAccessAsync(ClientBusinessRuleAccess model);
        Task DeleteClientBusinessRuleAccessAsync(Guid id);

    }
}
