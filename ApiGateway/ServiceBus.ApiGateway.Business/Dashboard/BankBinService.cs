
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class BankBinService : IBankBinService
    {
        private readonly IBankBinExceptionFactory _bankBinExceptionFactory;
        private readonly BaseContext _baseContext;
        public BankBinService(BaseContext baseContext, IBankBinExceptionFactory bankBinExceptionFactory)
        {
            _baseContext = baseContext;
            _bankBinExceptionFactory = bankBinExceptionFactory;
        }

        public Task<List<BankBin>> GetAsync()
        {
            return _baseContext.BankBins.ToListAsync();
        }
        public async Task<BankBin> GetByIdAsync(Guid bankBinId)
        {
            var bankBin = await _baseContext
                .BankBins
                .FirstOrDefaultAsync(a => a.Id == bankBinId);

            if (bankBin is null)
                throw _bankBinExceptionFactory.BankBinNotFound(bankBinId);

            return bankBin;
        }


        public async Task CreateAsync(BankBin bankBin)
        {
            bool isExist = await IsBankBinExistsAsync(bankBin.Bin);
            if (isExist)
                throw _bankBinExceptionFactory.DuplicateBankBin(bankBin.Bin);

            _baseContext.BankBins.Add(bankBin);

            await _baseContext.SaveChangesAsync(true);
        }

        public Task<bool> IsBankBinExistsAsync(int bin)
        {
            return _baseContext.BankBins.AnyAsync(a => a.Bin == bin);
        }
        public async Task<BankBin> UpdateAsync(BankBin data)
        {
            var bankBin = await _baseContext.BankBins.FirstOrDefaultAsync(c => c.Id == data.Id);
            if (bankBin == null)
                throw _bankBinExceptionFactory.BankBinNotFound(data.Id);

            bankBin.Bin = data.Bin;
            bankBin.FaName = data.FaName;
            bankBin.EnName = data.EnName;

            await _baseContext.SaveChangesAsync(true);
            return bankBin;
        }

        public async Task DeleteAsync(Guid bankBinId)
        {
            var bankBin = await _baseContext.BankBins.FirstOrDefaultAsync(c => c.Id == bankBinId);
            if (bankBin is null)
                throw _bankBinExceptionFactory.BankBinNotFound(bankBinId);

            _baseContext.BankBins.Remove(bankBin);
            try
            {
                await _baseContext.SaveChangesAsync(true);
            }
            catch (DbUpdateException)
            {
                throw _bankBinExceptionFactory.InvalidBankBinDelete(bankBin.FaName, bankBin.Id);
            }

        }
    }
}
