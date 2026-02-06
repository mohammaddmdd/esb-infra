using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IBankService
    {
        Task<List<Bank>> GetBanksAsync();
    }
}