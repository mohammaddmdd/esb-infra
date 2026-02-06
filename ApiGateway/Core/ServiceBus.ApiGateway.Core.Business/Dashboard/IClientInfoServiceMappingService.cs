using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IClientInfoServiceMappingService
    {
        Task<List<ClientInfoServiceMappingApis>> GetClientInfoServiceMappingsAsync();
        Task AddClientInfoServiceMappingAsync(ClientInfoServiceMapping clientInfoServiceMapping);
        Task<ClientInfoServiceMapping> UpdateClientInfoServiceMapping(int clientInfoServiceMappingId, string clientInfoServiceId);
        Task DeleteClientInfoServiceMappingAsync(int clientInfoServiceMappingId);
        Task<ClientInfoServiceMapping> GetClientInfoServiceMappingAsync(int clientInfoServiceMappingId);
        Task<ClientInfoServiceMapping> GetClientInfoServiceMappingByClientInfoServiceIdAsync(string clientInfoServiceId);
    }
}