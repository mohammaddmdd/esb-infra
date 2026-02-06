
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Logging;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class BankVersionService : IBankVersionService
    {
        private readonly IBankVersionExceptionFactory _BankVersionExceptionFactory;
        private readonly BaseContext _baseContext;
        private readonly ILogger<BankVersionService> _logger;

        public BankVersionService(BaseContext baseContext, IBankVersionExceptionFactory BankVersionExceptionFactory, ILogger<BankVersionService> logger)
        {
            _baseContext = baseContext;
            _BankVersionExceptionFactory = BankVersionExceptionFactory;
            _logger = logger;
        }

        public async Task<List<BankVersion>> GetAsync()
        {
            _logger.LogInformation($"Starting GetAsync for {nameof(GetAsync)}");
            try
            {
                var result =  await _baseContext.BankVersions.ToListAsync();
                if (result.Any())
                    _logger.LogInformation($"{nameof(GetAsync)} completed successfully, Total BankVersions: {result.Count}");
                else
                    _logger.LogWarning($"{nameof(GetAsync)} returned empty list");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching BankVersions list");
                throw;
            }
        }

        public async Task<BankVersion> GetByIdAsync(Guid BankVersionId)
        {
            _logger.LogInformation($"Starting {nameof(GetByIdAsync)}: BankVersionId: {BankVersionId}");

            var BankVersion = await _baseContext
                .BankVersions
                .FirstOrDefaultAsync(a => a.Id == BankVersionId);

            if (BankVersion is null)
            {
                _logger.LogWarning($"BankVersion not found: BankVersionId: {BankVersionId}");
                throw _BankVersionExceptionFactory.BankVersionNotFound(BankVersionId);
            }

            _logger.LogInformation($"BankVersion found: BankVersionId: {BankVersionId}, Bank_Name: {BankVersion.Bank_Name}");
            return BankVersion;
        }


        public async Task CreateAsync(BankVersion bankVersion)
        {
            _logger.LogInformation($"Starting CreateAsync. bankVersion :  {bankVersion?.ToSafeJson()}");

            bool isExist = await IsBankVersionExistsAsync(bankVersion.Bank_Name, bankVersion.Using_Version);
            if (isExist)
            {
                _logger.LogWarning($"Duplicate BankVersion detected: Bank_Name: {bankVersion.Bank_Name}");
                throw _BankVersionExceptionFactory.DuplicateBankVersion(bankVersion.Bank_Name, bankVersion.Using_Version.ToFileVersion());
            }

            bankVersion.Bank_Name = bankVersion.Bank_Name.ToLower();
            bankVersion.InsertDate = DateTime.Now;
            _baseContext.BankVersions.Add(bankVersion);

            try
            {
                await _baseContext.SaveChangesAsync(true);
                _logger.LogInformation($"BankVersion created successfully: Id: {bankVersion.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while creating BankVersion: Bank_Name: {bankVersion?.Bank_Name}");
                throw;
            }
        }

        public async Task<bool> IsBankVersionExistsAsync(string name, long version)
        {
            _logger.LogInformation($"IsBankVersionExistsAsync Started : name: {name}, version: {version}");
            return await _baseContext.BankVersions.AnyAsync(a => a.Bank_Name == name && a.Using_Version == version);
        }

        public async Task<BankVersion> UpdateAsync(BankVersion data)
        {
            _logger.LogInformation($"Starting UpdateAsync . data : {data?.ToSafeJson()} ");

            var bankVersion = await _baseContext.BankVersions.FirstOrDefaultAsync(c => c.Id == data.Id);
            if (bankVersion == null)
            {
                _logger.LogWarning($"BankVersion not found for update: Id: {data?.Id}");
                throw _BankVersionExceptionFactory.BankVersionNotFound(data.Id);
            }

            _logger.LogInformation($"BankVersion found for update: Id: {bankVersion.Id}");

            var dublicateBankVersion = await _baseContext.BankVersions.FirstOrDefaultAsync(c => c.Using_Version == data.Using_Version && c.Bank_Name == data.Bank_Name);
            if (dublicateBankVersion != null)
            {
                _logger.LogWarning($"Duplicate BankVersion detected during update: Bank_Name: {data.Bank_Name}");
                throw _BankVersionExceptionFactory.DuplicateBankVersion(data.Bank_Name,data.Using_Version.ToFileVersion());
            }

            bankVersion.Using_Version = data.Using_Version;
            bankVersion.Bank_Name = data.Bank_Name.ToLower();
            bankVersion.InsertDate = DateTime.Now;

            try
            {
                await _baseContext.SaveChangesAsync(true);
                _logger.LogInformation($"BankVersion updated successfully: Id: {bankVersion.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while updating BankVersion: Id: {data?.Id}");
                throw;
            }

            return bankVersion;
        }

        public async Task DeleteAsync(Guid bankVersionId)
        {
            _logger.LogInformation("Starting DeleteAsync: bankVersionId: {BankVersionId}", bankVersionId);

            var bankVersion = await _baseContext.BankVersions.FirstOrDefaultAsync(c => c.Id == bankVersionId);
            if (bankVersion is null)
            {
                _logger.LogWarning("BankVersion not found for deletion: bankVersionId: {BankVersionId}", bankVersionId);
                throw _BankVersionExceptionFactory.BankVersionNotFound(bankVersionId);
            }

            _logger.LogInformation("BankVersion found for deletion: Id: {Id}, Bank_Name: {BankName}", bankVersionId, bankVersion.Bank_Name);

            _baseContext.BankVersions.Remove(bankVersion);
            try
            {
                await _baseContext.SaveChangesAsync(true);
                _logger.LogInformation("BankVersion deleted successfully: Id: {Id}", bankVersionId);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error occurred while deleting BankVersion: Id: {Id}", bankVersionId);
                throw _BankVersionExceptionFactory.InvalidBankVersionDelete(bankVersion.Bank_Name, bankVersion.Id);
            }

        }
    }
}
