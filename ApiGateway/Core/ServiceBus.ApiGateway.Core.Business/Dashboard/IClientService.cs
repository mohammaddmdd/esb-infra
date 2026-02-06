using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IClientService
    {
        //Task<List<Client>> GetClientListAsync(int? customerId, string apiKey, string clientName);
        Task<GridPageResult<Client>> GetClientsAsync(GridRequestModel request, CancellationToken cancellationToken = default);
		IQueryable<Client> GetPagedClients(int? customerId, string apiKey, string clientName);
        Task<Client> GetClientByIdAsync(int clientId);
        Task<Client> UpdateClient(ClientUpdateModel clientInfo);
		Task<bool> BulkUpdateEnabledFieldAsync(int? customerId, IEnumerable<int> clientsIds, bool enabled, CancellationToken cancellationToken);
		Task DeleteClientAsync(int clientId);


        Task<List<ClientIp>> GetClientIpAsync(int clientId);
        Task<bool> DeleteClientIpAsync(IEnumerable<ClientIpModel> model);
        Task<bool> UpdateClientIpAsync(ClientIpModel model);
        Task<bool> AddRangeClientIpAsync(AddRangeClientIpModel model);
        //Task<bool> AddOrUpdateClientIpAsync(ClientIpModel model);

        Task<List<ClientAccount>> GetClientAccounts(int clientId);
        Task<bool> DeleteClientAccountAsync(int clientAccountId);
        Task<bool> UpdateClientAccountAsync(ClientAccountModel model);
        Task<bool> AddClientAccountAsync(ClientAccountModel model);

    }
}
