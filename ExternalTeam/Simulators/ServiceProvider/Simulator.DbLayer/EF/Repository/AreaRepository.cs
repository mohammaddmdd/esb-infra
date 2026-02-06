using System;
using System.Linq;
using Simulator.Shared.Enums;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Simulator.Shared.Resources;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Models.EntityModels;
using Microsoft.Extensions.Configuration;

namespace Simulator.DbLayer.EF.Repository
{
    public class AreaRepository : BaseRepository<Area>, IAreaRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly ILogger _logger;

        public AreaRepository(SimulatorDbContext context, ILogger<AreaRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DbResult<Area>> GetArea(long id, Role role, int areaId)
        {
            var existingArea = await _context.Areas.AsNoTracking().Where(m => m.Id == id).FirstOrDefaultAsync();

            if (existingArea == null)
                return await DbResultFailed<Area>.Create(string.Format(MessageResource.AreaNotFound, id), failureType: FailureType.NotFound);
            _logger.SimulatorEntityPersistence($"Area with ID:{existingArea?.Id} found");

            return await DbResultSuccess<Area>.Create(existingArea);
        }

        public async Task<DbResult<IEnumerable<Area>>> GetAreas(Role role)
        {
            if (role != Role.SuperAdmin)
                return await DbResultFailed<IEnumerable<Area>>.Create(string.Format(MessageResource.AccessDenied), 403, failureType: FailureType.Forbidden);

            var areas = await _context.Areas.AsNoTracking().ToListAsync();
            _logger.SimulatorEntityPersistence($"{areas?.Count} Areas found");
            return await DbResultSuccess<IEnumerable<Area>>.Create(areas);
        }

        public async Task<DbResult<IEnumerable<Area>>> GetAreaList(Role role, int areaId)
        {
            if (role == Role.User)
                return await DbResultFailed<IEnumerable<Area>>.Create(string.Format(MessageResource.AccessDenied), 403, failureType: FailureType.Forbidden);

            var areas = role == Role.SuperAdmin ? await _context.Areas.AsNoTracking().ToListAsync() : await _context.Areas.Where(x => x.Id == areaId).AsNoTracking().ToListAsync();
            _logger.SimulatorEntityPersistence($"{areas?.Count} Areas found");
            return await DbResultSuccess<IEnumerable<Area>>.Create(areas);
        }

        public async Task<DbResult<IEnumerable<Area>>> GetAreas(long id, Role role, int areaId)
        {
            var areas = await _context.Areas.Where(x => x.Id == id).AsNoTracking().ToListAsync();
            _logger.SimulatorEntityPersistence($"{areas?.Count} Areas found");
            return await DbResultSuccess<IEnumerable<Area>>.Create(areas);
        }

        public async Task<DbResult<List<int>>> GetGeneralAreaIds(List<string> generalAreas)
        {
            var areaIds = await _context.Areas.Include(a => a.ApiKeys).Where(a => generalAreas.Contains(a.Name)).Select(a => a.Id).ToListAsync();
            _logger.SimulatorEntityPersistence($"GeneralAreaIdsAre: {string.Join(',', areaIds)}");
            return await DbResultSuccess<List<int>>.Create(areaIds);
        }

        public async Task<DbResult<int>> GetAreaIdFromApiKey(string apiKey)
        {
            var areaId = _context.Areas.Include(a => a.ApiKeys.Where(ak => ak.Value == apiKey)).FirstOrDefault(a => a.ApiKeys.FirstOrDefault(a => a.Value == apiKey) != null)?.Id ?? 0;
            _logger.SimulatorEntityPersistence($"ApiKey: {apiKey} AreaIdIs:{areaId}");
            return await DbResultSuccess<int>.Create(areaId);
        }

        public async Task<DbResult<bool>> UpSertArea(List<Area> Areas, long userId, int areaId, Role role)
        {
            Area Area = null;
            try
            {
                foreach (var m in Areas)
                {
                    Area = m;
                    if (Area.Id == 0)
                    {
                        await _context.Areas.AddAsync(Area);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var existingArea = await _context.Areas.FindAsync(Area.Id);
                        if (existingArea == null)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AreaNotFound, Area.Id), failureType: FailureType.NotFound);

                        existingArea.Name = Area.Name;

                        _context.Entry(existingArea).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                }
                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, Area);
            }
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, Area Area = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    case 2601:
                        if (ex.Message.Contains("IX_Area_Name"))
                            result.Message = string.Format(MessageResource.AreaNameIsDuplicate, Area?.Name);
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
