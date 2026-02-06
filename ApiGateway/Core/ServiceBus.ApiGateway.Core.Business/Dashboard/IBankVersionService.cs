using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IBankVersionService
    {
        Task<List<BankVersion>> GetAsync();
        Task<BankVersion> GetByIdAsync(Guid bankId);
        Task CreateAsync(BankVersion bankVersion);
        Task<BankVersion> UpdateAsync(BankVersion data);
        Task DeleteAsync(Guid bankBinId);
    }
}
