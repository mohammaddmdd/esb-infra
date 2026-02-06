using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IBankBinService
    {
        Task<List<BankBin>> GetAsync();
        Task<BankBin> GetByIdAsync(Guid bankBinId);
        Task CreateAsync(BankBin bankBin);
        Task<BankBin> UpdateAsync(BankBin data);
        Task DeleteAsync(Guid bankBinId);
    }
}
