using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Enums;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Interfaces;

namespace Simulator.DbLayer.EF.Repository
{
    public class ApiKeyRepository : BaseRepository<ApiKey>, IApiKeyRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly ILogger _logger;

        public ApiKeyRepository(SimulatorDbContext context, ILogger<ApiKeyRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DbResult<ApiKey>> GetApiKey(long id, Role role, int areaId)
        {
            var existingApiKey = role == Role.SuperAdmin
                ? await _context.ApiKeys.AsNoTracking().Where(m => m.Id == id).FirstOrDefaultAsync()
               : await _context.ApiKeys.AsNoTracking().Where(m => m.Id == id && m.AreaId == areaId).FirstOrDefaultAsync();

            if (existingApiKey == null)
                return await DbResultFailed<ApiKey>.Create(string.Format(MessageResource.ApiKeyNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"ApiKey with ID:{existingApiKey?.Id} found");

            return await DbResultSuccess<ApiKey>.Create(existingApiKey);
        }

        public async Task<DbResult<IEnumerable<ApiKey>>> GetApiKeys(Role role, int areaId)
        {
            var apiKeys = role == Role.SuperAdmin
                ? await _context.ApiKeys.Include(x => x.Area).AsNoTracking().ToListAsync()
               : await _context.ApiKeys.Include(x => x.Area).AsNoTracking().Where(m => m.AreaId == areaId).ToListAsync();
            _logger.SimulatorEntityPersistence($"{apiKeys?.Count} ApiKeys found");
            return await DbResultSuccess<IEnumerable<ApiKey>>.Create(apiKeys);
        }

        public async Task<DbResult<IEnumerable<ApiKey>>> GetApiKeysByAreaId(int areaId, Role role, int userAreaId)
        {
            var apiKeys = role == Role.SuperAdmin
                ? await _context.ApiKeys.Include(x => x.Area).AsNoTracking().Where(m => m.AreaId == areaId).ToListAsync()
               : await _context.ApiKeys.Include(x => x.Area).AsNoTracking().Where(m => m.AreaId == areaId && m.AreaId == userAreaId).ToListAsync();
            _logger.SimulatorEntityPersistence($"{apiKeys?.Count} ApiKeys found");
            return await DbResultSuccess<IEnumerable<ApiKey>>.Create(apiKeys);
        }

        public async Task<DbResult<bool>> DeleteApiKey(long id, Role role, int areaId)
        {
            try
            {
                if (role == Role.User)
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDeniedToRemove, id), failureType: FailureType.Forbidden);

                var existingApiKey = role == Role.SuperAdmin
                    ? await _context.ApiKeys.Where(m => m.Id == id).FirstOrDefaultAsync()
                    : await _context.ApiKeys.Where(m => m.Id == id && m.AreaId == areaId).FirstOrDefaultAsync();

                if (existingApiKey == null)
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ApiKeyNotFound, id), failureType: FailureType.NotFound);

                _logger.SimulatorEntityPersistence($"ApiKey with ID:{existingApiKey?.Id} found for deleting");
                _context.ApiKeys.Remove(existingApiKey);
                await _context.SaveChangesAsync();

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> UpSertApiKey(List<ApiKey> ApiKeys)
        {
            ApiKey apiKey = null;
            try
            {
                foreach (var m in ApiKeys)
                {
                    apiKey = m;
                    if (apiKey.Id == 0)
                    {
                        await _context.ApiKeys.AddAsync(apiKey);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var existingApiKey = await _context.ApiKeys.FindAsync(apiKey.Id);
                        if (existingApiKey == null)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ApiKeyNotFound, apiKey.Id), failureType: FailureType.NotFound);

                        existingApiKey.Value = apiKey.Value;
                        existingApiKey.AreaId = apiKey.AreaId;

                        _context.Entry(existingApiKey).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                }
                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, apiKey);
            }
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, ApiKey entity = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    case 2601:
                        if (ex.Message.Contains("IX_ApiKey_Value"))
                            result.Message = string.Format(MessageResource.ApiKeyValueIsDuplicate, entity?.Value);
                        break;
                    default:
                        result.Message = ex.Message;
                        break;
                }
            }
            _logger.EntityPersistenceCatch(result.Message, ex);
            return result;
        }
    }
}
