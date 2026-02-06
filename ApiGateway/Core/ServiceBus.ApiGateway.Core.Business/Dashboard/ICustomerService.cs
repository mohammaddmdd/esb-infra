using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetCustomersAsync();
        Task AddCustomerAsync(Customer customer);
        Task UpdateCustomerClients(int customerId, bool isSendSms, IEnumerable<ClientUpdateModel> clients);
        Task<Customer> UpdateCustomer(int customerId, string name, bool enabled);
        Task<bool> BulkUpdateEnabledFieldAsync(IEnumerable<int> customersIds, bool enabled, CancellationToken cancellationToken);
        Task DeleteCustomerAsync(int customerId);
        Task<Customer> GetCustomerAsync(int customerId);
        Task<bool> CanDeleteCustomerAsync(int customerId);
        Task<string> SetSHA1(string command);
        Task SendResetCodeSms(string userName);
        Task SendResetCodeMail(string userName);
    }
}