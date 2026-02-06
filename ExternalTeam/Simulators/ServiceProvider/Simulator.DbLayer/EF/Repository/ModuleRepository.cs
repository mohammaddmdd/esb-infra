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
    public class ModuleRepository : BaseRepository<Module>, IModuleRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly IModuleApiRepository _moduleApiRepository;
        private readonly IAreaRepository _areaRepository;
        private readonly IScenarioRepository _scenarioRepository;
        private readonly IConditionRepository _conditionRepository;

        public ModuleRepository(SimulatorDbContext context, ILogger<ModuleRepository> logger, IConfiguration configuration, IModuleApiRepository moduleApiRepository, IScenarioRepository scenarioRepository, IConditionRepository conditionRepository, IAreaRepository areaRepository)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _moduleApiRepository = moduleApiRepository;
            _scenarioRepository = scenarioRepository;
            _conditionRepository = conditionRepository;
            _areaRepository = areaRepository;
        }

        public async Task<DbResult<Module>> GetModule(long id)
        {
            var existingModule = await _context.Modules.Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).AsNoTracking().Where(m => m.Id == id && m.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingModule == null)
                return await DbResultFailed<Module>.Create(string.Format(MessageResource.ModuleNotFound, id), failureType: FailureType.NotFound);
            _logger.SimulatorEntityPersistence($"Module with ID:{existingModule?.Id} found");

            return await DbResultSuccess<Module>.Create(existingModule);
        }

        public async Task<DbResult<Module>> GetModule(long id, Role role, int areaId)
        {
            var existingModule = role == Role.SuperAdmin
                ? await _context.Modules.Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).ThenInclude(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).ThenInclude(s => s.Conditions.Where(m => m.State != State.IsDeleted)).AsNoTracking().Where(m => m.Id == id && m.State != State.IsDeleted).FirstOrDefaultAsync()
                : await _context.Modules.Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).ThenInclude(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).ThenInclude(s => s.Conditions.Where(m => m.State != State.IsDeleted)).AsNoTracking().Where(m => m.Id == id && m.AreaId == areaId && m.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingModule == null)
                return await DbResultFailed<Module>.Create(string.Format(MessageResource.ModuleNotFound, id), failureType: FailureType.NotFound);
            _logger.SimulatorEntityPersistence($"Module with ID:{existingModule?.Id} found");

            return await DbResultSuccess<Module>.Create(existingModule);
        }

        public async Task<DbResult<Module>> GetModule(string name, Role role, int areaId)
        {
            var existingModule = role == Role.SuperAdmin
                ? _context.Modules.Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).ThenInclude(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).ThenInclude(s => s.Conditions.Where(m => m.State != State.IsDeleted)).AsNoTracking().AsEnumerable().Where(m => m.Name?.Trim('/')?.ToLower() == name.Trim('/')?.ToLower() && m.State != State.IsDeleted).FirstOrDefault()
                : _context.Modules.Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).ThenInclude(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).ThenInclude(s => s.Conditions.Where(m => m.State != State.IsDeleted)).AsNoTracking().AsEnumerable().Where(m => m.Name?.Trim('/')?.ToLower() == name.Trim('/')?.ToLower() && m.AreaId == areaId && m.State != State.IsDeleted).FirstOrDefault();


            if (existingModule == null)
                return await DbResultFailed<Module>.Create(string.Format(MessageResource.ModuleNotFoundByName, name), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"Module with ID:{existingModule?.Id} found");
            return await DbResultSuccess<Module>.Create(existingModule);
        }

        public async Task<DbResult<IEnumerable<Module>>> GetModules()
        {
            var modules = await _context.Modules.AsNoTracking().Where(m => m.State != State.IsDeleted).ToListAsync();
            _logger.SimulatorEntityPersistence($"{modules?.Count} Modules found");
            return await DbResultSuccess<IEnumerable<Module>>.Create(modules);
        }
        //public async Task<DbResult<IEnumerable<Module>>> GetModules(long id, Role role, int areaId,string areaName)
        //{
        //    var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
        //    var modules = await _context.Modules.Include(x => x.User).Where(x => x.Id == id).AsNoTracking().ToListAsync();
        //    if (generalAreas.Any(x => x.ToLower() == areaName.ToLower()) && role == Role.SuperAdmin)
        //    {
        //        modules = 
        //    }
        //    else
        //    {
        //        foreach (var generalArea in generalAreas)
        //        {
        //            var generalModules = await _context.Modules.Include(x => x.User).Include(x => x.Area).Where(x => x.Area.Name == generalArea).AsNoTracking().ToListAsync();
        //            modules.AddRange(generalModules);
        //        }
        //        var userModeules = await _context.Modules.Include(x => x.User).Where(x => x.AreaId == areaId).AsNoTracking().ToListAsync();
        //        modules.AddRange(userModeules);
        //    }
        //    _logger.SimulatorEntityPersistence($"{modules.Count} Modules found");
        //    return await DbResultSuccess<IEnumerable<Module>>.Create(modules);
        //}
        public async Task<DbResult<IEnumerable<ModuleWithUserRole>>> GetModules(string areaName, int areaId, Role role)
        {
            var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
            var modules = new List<Module>();
            if (generalAreas.Any(x => x.ToLower() == areaName.ToLower()))//&& role == Role.SuperAdmin)
            {
                modules = await _context.Modules.Include(x => x.User).Where(m => m.AreaId == areaId && m.State != State.IsDeleted).AsNoTracking().ToListAsync();
            }
            else
            {
                var userModeules = await _context.Modules.Include(x => x.User).Where(x => x.AreaId == areaId && x.State != State.IsDeleted).AsNoTracking().ToListAsync();
                if (userModeules.Any())
                {
                    modules.AddRange(userModeules);
                }
                else
                {
                    foreach (var generalArea in generalAreas)
                    {
                        var generalModules = await _context.Modules.Include(x => x.User).Include(x => x.Area).Where(x => x.Area.Name == generalArea && x.State != State.IsDeleted).AsNoTracking().ToListAsync();
                        modules.AddRange(generalModules);
                    }
                }
            }

            _logger.SimulatorEntityPersistence($"{modules?.Count} Modules found");
            var moduleWithUserRole = modules.Select(module => ModuleWithUserRole.Create(module));
            return await DbResultSuccess<IEnumerable<ModuleWithUserRole>>.Create(moduleWithUserRole);
        }

        public async Task<DbResult<IEnumerable<Module>>> GetModulesByUserId(long userId)
        {
            var modules = await _context.Modules.Where(m => m.UserId == userId && m.State != State.IsDeleted).AsNoTracking().ToListAsync();
            _logger.SimulatorEntityPersistence($"{modules?.Count} Modules found");
            return await DbResultSuccess<IEnumerable<Module>>.Create(modules);
        }

        public async Task<DbResult<bool>> DeleteModule(long id, int areaId, Role role)
        {
            try
            {
                var existingModule = role == Role.SuperAdmin
                    ? await _context.Modules.Include(m => m.Area).Include(m => m.User).Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).SingleOrDefaultAsync(m => m.Id == id && m.State != State.IsDeleted)
                    : await _context.Modules.Include(m => m.Area).Include(m => m.User).Include(m => m.ModuleApis.Where(m => m.State != State.IsDeleted)).SingleOrDefaultAsync(m => m.Id == id && m.State != State.IsDeleted && m.AreaId == areaId);
                _logger.SimulatorEntityPersistence($"Module with ID:{existingModule?.Id} found for deleting");

                if (existingModule == null)
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ModuleNotFound, id), failureType: FailureType.NotFound);
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                if (role != Role.SuperAdmin && (existingModule.User.Role == Role.SuperAdmin || generalAreas.Any(x => x.ToLower() == existingModule.Area.Name)))
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDeniedToRemove, id), failureType: FailureType.Forbidden);

                if (existingModule.ModuleApis == null || !existingModule.ModuleApis.Any())
                {
                    existingModule.State = State.IsDeleted;
                    existingModule.Name = existingModule.Name + '_' + Guid.NewGuid();
                    //_context.Modules.Remove(existingModule);
                    _context.Entry(existingModule).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return await DbResultSuccess<bool>.Create(true);
                }
                else
                    return await DbResultFailed<bool>.Create(data: false, message: MessageResource.ModuleCanNotBeDeleted);
            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> SetModuleIsDeleted(long moduleId)
        {
            try
            {
                var existingModules = await _context.Modules.Where(m => m.Id == moduleId && m.State != State.IsDeleted).ToListAsync();

                if (existingModules == null || !existingModules.Any())
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ModuleNotFound, moduleId), failureType: FailureType.NotFound);
                _logger.SimulatorEntityPersistence($"Modules with ID:{string.Join(',', existingModules?.Select(e => e.Id))} found for deleting");
                foreach (var mdl in existingModules)
                {
                    mdl.State = State.IsDeleted;
                    _context.Entry(mdl).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> UpSertModule(List<Module> modules, long userId, int areaId, Role role)
        {
            Module module = null;
            try
            {
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                var generalAreaIds = (await _areaRepository.GetGeneralAreaIds(generalAreas))?.ResultData;

                foreach (var m in modules)
                {
                    module = m;
                    if (module.Id == 0)
                    {
                        module.UserId = userId;
                        module.AreaId = areaId;
                        await _context.Modules.AddAsync(module);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var existingModule = await _context.Modules.Where(m => m.Id == module.Id && m.State != State.IsDeleted).FirstOrDefaultAsync();
                        if (existingModule == null)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ModuleNotFound, module.Id), failureType: FailureType.NotFound);
                        if (role != Role.SuperAdmin && existingModule.AreaId != areaId)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);

                        existingModule.Name = module.Name;
                        existingModule.Description = module.Description;
                        existingModule.State = module.State;
                        existingModule.UserId = generalAreaIds.Contains(areaId) ? existingModule.UserId : userId;
                        existingModule.AreaId = generalAreaIds.Contains(areaId) ? existingModule.AreaId : areaId;
                        // existingModule.AreaId = role == Role.SuperAdmin ? existingModule.AreaId : areaId;

                        _context.Entry(existingModule).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                }
                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, module);
            }
        }

        public Task<List<Module>> GetActiveModules()
        {
            return Task.Run(() => _context.Modules
               .Where(m => m.State == State.Active)
               .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
               .ThenInclude(m => m.Scenarios.Where(s => s.State == State.Active))
               .ThenInclude(s => s.Conditions.Where(c => c.State != State.IsDeleted))
               .ToList());
        }

        public async Task<List<Module>> GetActiveModules(int areaId)
        {
            var modules = await _context.Modules
             .Where(m => m.State == State.Active && m.AreaId == areaId)
             .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
             .ThenInclude(m => m.Template)
             .ThenInclude(t => t.SPResponse)
             .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
             .ThenInclude(m => m.Scenarios.Where(s => s.State == State.Active))
             .ThenInclude(s => s.Conditions.Where(c => c.State != State.IsDeleted)).ToListAsync();

            return modules;
            //return Task.Run(() =>
            // _context.Modules
            // .Where(m => m.State == State.Active && m.AreaId == areaId)
            // .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
            // .ThenInclude(m => m.Template)
            // .ThenInclude(t => t.SPResponse)
            // .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
            // .ThenInclude(m => m.Scenarios.Where(s => s.State == State.Active))
            // .ThenInclude(s => s.Conditions.Where(c => c.State != State.IsDeleted))
            // .ToList());
        }

        public Task<List<Module>> GetActiveModules(List<int> areaIds)
        {
            return Task.Run(() =>
              _context.Modules
              .Where(m => m.State == State.Active && areaIds.Contains(m.AreaId))
              .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
              .ThenInclude(m => m.Template)
              .ThenInclude(t => t.SPResponse)
              .Include(m => m.ModuleApis.Where(a => a.State == State.Active))
              .ThenInclude(m => m.Scenarios.Where(s => s.State == State.Active))
              .ThenInclude(s => s.Conditions.Where(c => c.State != State.IsDeleted))
              .ToList());
        }

        public async Task<DbResult<bool>> DeleteModuleApiAndDependencies(DbResult<ModuleApi> moduleApi)
        {
            var scenarioIds = moduleApi.ResultData.Scenarios.Select(ma => ma.Id);

            if (scenarioIds != null && scenarioIds.Any())
            {
                var isModuleApiDeleted = false;
                foreach (var item in scenarioIds)
                {
                    var delConditionResult = await _conditionRepository.SetConditionIsDeleted(item);
                    if (delConditionResult.IsSuccess)
                    {
                        var delScenarioResult = await _scenarioRepository.SetScenarioIsDeleted(item);
                        if (delScenarioResult.IsSuccess)
                        {
                            if (!isModuleApiDeleted)
                            {
                                var delModuleApiResult = await _moduleApiRepository.SetModuleApiIsDeleted(moduleApi.ResultData.Id);
                                if (delModuleApiResult.IsSuccess)
                                {
                                    isModuleApiDeleted = true;
                                    continue;
                                }
                                else
                                    return await DbResultFailed<bool>.Create(data: false, message: delModuleApiResult.Message, failureType: FailureType.BadRequest);
                            }
                            else
                                continue;
                        }
                        else
                            return await DbResultFailed<bool>.Create(data: false, message: delScenarioResult.Message, failureType: FailureType.BadRequest);
                    }
                    else
                        return await DbResultFailed<bool>.Create(data: false, message: delConditionResult.Message, failureType: FailureType.BadRequest);
                }

                return await DbResultSuccess<bool>.Create(true);
            }
            else
            {
                var delModuleApiResult = await _moduleApiRepository.SetModuleApiIsDeleted(moduleApi.ResultData.Id);
                if (delModuleApiResult.IsSuccess)
                    return await DbResultSuccess<bool>.Create(true);
                else
                    return await DbResultFailed<bool>.Create(data: false, message: delModuleApiResult.Message, failureType: FailureType.BadRequest);
            }
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, Module module = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    case 2601:
                        if (ex.Message.Contains("IX_Module_Name"))
                            result.Message = string.Format(MessageResource.ModuleNameIsDuplicate, module?.Name);
                        break;
                    case 547:
                        if (ex.Message.Contains("ModuleApi"))
                            result.Message = MessageResource.ModuleCanNotBeDeleted;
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
