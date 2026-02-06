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
using Simulator.Shared.Helpers;
using Simulator.Shared.Models.Options;
using Microsoft.Extensions.Configuration;

namespace Simulator.DbLayer.EF.Repository
{
    public class ScenarioRepository : BaseRepository<Scenario>, IScenarioRepository
    {
        private readonly ILogger _logger;
        private readonly SimulatorDbContext _context;
        private readonly PostmanOptions _postmanOptions;
        private readonly IConfiguration _configuration;
        private readonly IAreaRepository _areaRepository;

        public ScenarioRepository(SimulatorDbContext context, ILogger<ScenarioRepository> logger, PostmanOptions postmanOptions, IConfiguration configuration, IAreaRepository areaRepository)
        {
            _logger = logger;
            _context = context;
            _configuration = configuration;
            _postmanOptions = postmanOptions;
            _areaRepository = areaRepository;
        }

        public async Task<DbResult<Scenario>> GetScenario(long id, Role role, int areaId)
        {
            var existingScenario = role == Role.SuperAdmin
                ? await _context.Scenarios.Include(s => s.ScenarioModuleApi).AsNoTracking().Where(m => m.Id == id && m.State != State.IsDeleted).FirstOrDefaultAsync()
                : await _context.Scenarios.Include(s => s.ScenarioModuleApi).AsNoTracking().Where(m => m.Id == id && m.AreaId == areaId && m.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingScenario == null)
                return await DbResultFailed<Scenario>.Create(string.Format(MessageResource.ScenarioNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"Scenario with ID:{existingScenario?.Id} found");
            return await DbResultSuccess<Scenario>.Create(existingScenario);
        }

        public async Task<DbResult<Scenario>> GetScenario(long id)
        {
            var existingScenario = await _context.Scenarios.Include(x => x.User).Include(s => s.ScenarioModuleApi).Where(m => m.Id == id && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();

            if (existingScenario == null)
                return await DbResultFailed<Scenario>.Create(string.Format(MessageResource.ScenarioNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"Scenario with ID:{existingScenario?.Id} found");
            return await DbResultSuccess<Scenario>.Create(existingScenario);
        }

        public async Task<DbResult<Scenario>> UpdateScenarioPostman(long id)
        {
            Scenario Scenario = null;
            try
            {
                var scenario = await _context.Scenarios.Include(s => s.Area).ThenInclude(a => a.ApiKeys).Include(s => s.User).Include(s => s.ScenarioModuleApi).Include(s => s.Conditions.Where(c => c.State != State.IsDeleted)).FirstOrDefaultAsync(s => s.Id == id && s.State != State.IsDeleted);
                if (scenario == null)
                    return await DbResultFailed<Scenario>.Create(rsCode: 404, message: string.Format(MessageResource.ScenarioNotFound, scenario.Id), failureType: FailureType.NotFound);
                if (scenario.Conditions == null || !scenario.Conditions.Any())
                    return await DbResultFailed<Scenario>.Create(rsCode: 404, message: string.Format(MessageResource.ConditionScenarioNotFound, scenario.Id), failureType: FailureType.NotFound);
                scenario.Postman = PostmanGenerator.Generate(scenario, _postmanOptions).ToJson();

                _context.Entry(scenario).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return await DbResultSuccess<Scenario>.Create(scenario);
            }
            catch (Exception ex)
            {
                return await DbResultFailed<Scenario>.Create(message: ex.Message, failureType: FailureType.BadRequest);
            }
        }

        public async Task<DbResult<IEnumerable<ScenarioWithRole>>> GetScenariosByModuleApiId(long moduleApiId, string areaName, int areaId, Role role)
        {
            var moduleApi = await _context.ModuleApis.Include(x => x.User).Include(x => x.ApiModule).ThenInclude(x => x.User).Where(m => m.Id == moduleApiId && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();
            if (moduleApi == null)
                return await DbResultFailed<IEnumerable<ScenarioWithRole>>.Create(string.Format(MessageResource.ModuleApiNotFound, moduleApiId), failureType: FailureType.NotFound);
            var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
            var scenarios = new List<Scenario>();
            if (role == Role.SuperAdmin)
            {
                if (generalAreas.Any(x => x.ToLower() == areaName.ToLower()))
                {
                    scenarios = await _context.Scenarios.Include(x => x.User).Include(x => x.ScenarioModuleApi).AsNoTracking().Where(ma => ma.ModuleApiId == moduleApiId && ma.AreaId == areaId && ma.State != State.IsDeleted).ToListAsync();
                }
                else
                {
                    return await DbResultFailed<IEnumerable<ScenarioWithRole>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);
                }
            }
            else
            {
                if ((moduleApi.AreaId == areaId || moduleApi.User.Role == Role.SuperAdmin) && (moduleApi.ApiModule.AreaId == areaId || moduleApi.ApiModule.User.Role == Role.SuperAdmin))
                {
                    var userScenarios = await _context.Scenarios.Include(x => x.User).Include(x => x.ScenarioModuleApi).AsNoTracking().Where(ma => ma.ModuleApiId == moduleApiId && ma.AreaId == areaId && ma.State != State.IsDeleted).ToListAsync();
                    if (userScenarios.Any())
                    {
                        scenarios.AddRange(userScenarios);
                    }
                    else
                    {
                        foreach (var generalArea in generalAreas)
                            scenarios.AddRange(await _context.Scenarios.Include(x => x.User).Include(x => x.Area).Include(x => x.ScenarioModuleApi).Where(x => x.Area.Name == generalArea && x.ModuleApiId == moduleApiId && x.State != State.IsDeleted).AsNoTracking().ToListAsync());
                    }
                }
                else
                    return await DbResultFailed<IEnumerable<ScenarioWithRole>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);
            }
            _logger.SimulatorEntityPersistence($"{scenarios?.Count} scenarios for ModuleApiId:{moduleApiId} found");

            //  return await DbResultSuccess<IEnumerable<ModuleApi>>.Create(moduleApis);
            var scenariosWithUserRole = scenarios.Select(sc => ScenarioWithRole.Create(sc));
            return await DbResultSuccess<IEnumerable<ScenarioWithRole>>.Create(scenariosWithUserRole);
        }

        public async Task<DbResult<Scenario>> GetScenarioCondition(long id, Role role, int areaId)
        {
            var existingScenario = role == Role.SuperAdmin
                ? await _context.Scenarios.AsNoTracking().Include(s => s.Conditions.Where(m => m.State != State.IsDeleted)).Where(s => s.Id == id && s.State != State.IsDeleted).FirstOrDefaultAsync()
                : await _context.Scenarios.AsNoTracking().Include(s => s.Conditions.Where(m => m.State != State.IsDeleted)).Where(s => s.Id == id && s.AreaId == areaId && s.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingScenario == null)
                return await DbResultFailed<Scenario>.Create(string.Format(MessageResource.ScenarioNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"Scenario with ID:{existingScenario?.Id} found");
            return await DbResultSuccess<Scenario>.Create(existingScenario);
        }

        public async Task<DbResult<IEnumerable<Scenario>>> GetScenarios()
        {
            var Scenarios = await _context.Scenarios.Where(s => s.State != State.IsDeleted).AsNoTracking().ToListAsync();
            _logger.SimulatorEntityPersistence($"{Scenarios?.Count} Scenarios found");
            return await DbResultSuccess<IEnumerable<Scenario>>.Create(Scenarios);
        }

        public async Task<DbResult<bool>> DeleteScenario(long id, Role role, int areaId)
        {
            try
            {
                var existingScenario = role == Role.SuperAdmin
                    ? await _context.Scenarios.Include(m => m.Area).Include(s => s.User).Where(s => s.Id == id && s.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync()
                    : await _context.Scenarios.Include(m => m.Area).Include(s => s.User).Where(s => s.Id == id && s.AreaId == areaId && s.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();

                if (existingScenario == null)
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ScenarioNotFound, id), failureType: FailureType.NotFound);

                _logger.SimulatorEntityPersistence($"Scenario with ID:{existingScenario?.Id} found for deleting");
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                if (role != Role.SuperAdmin && (existingScenario.User.Role == Role.SuperAdmin || generalAreas.Any(x => x.ToLower() == existingScenario.Area.Name)))
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDeniedToRemove, id), failureType: FailureType.Forbidden);

                _context.Scenarios.Remove(existingScenario);
                await _context.SaveChangesAsync();

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> SetScenarioIsDeleted(long scenarioId)
        {
            try
            {
                var existingScenarios = await _context.Scenarios.Where(m => m.Id == scenarioId && m.State != State.IsDeleted).ToListAsync();

                if (existingScenarios == null || !existingScenarios.Any())
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ScenarioNotFound, scenarioId), failureType: FailureType.NotFound);
                _logger.SimulatorEntityPersistence($"Scenarios with ID:{string.Join(',', existingScenarios?.Select(s => s.Id))} found for deleting");
                foreach (var scn in existingScenarios)
                {
                    scn.State = State.IsDeleted;
                    _context.Entry(scn).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> UpSertScenario(List<Scenario> Scenarios, long userId, int areaId, Role role)
        {
            Scenario Scenario = null;
            try
            {
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                var generalAreaIds = (await _areaRepository.GetGeneralAreaIds(generalAreas))?.ResultData;
                foreach (var scenario in Scenarios)
                {
                    Scenario = scenario;
                    if (Scenario.Id == 0)
                    {
                        Scenario.UserId = userId;
                        Scenario.AreaId = areaId;
                        await _context.Scenarios.AddAsync(Scenario);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var existingScenario = await _context.Scenarios.FirstOrDefaultAsync(s => s.Id == Scenario.Id && s.State != State.IsDeleted);
                        if (existingScenario == null)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ScenarioNotFound, Scenario.Id), failureType: FailureType.NotFound);

                        existingScenario.Name = scenario.Name;
                        existingScenario.Description = scenario.Description;
                        existingScenario.ModuleApiId = scenario.ModuleApiId;
                        existingScenario.ContentType = scenario.ContentType;
                        existingScenario.HttpStatusCode = scenario.HttpStatusCode;
                        existingScenario.ResponseHeader = scenario.ResponseHeader;
                        existingScenario.ResponseBody = scenario.ResponseBody;
                        existingScenario.State = scenario.State;
                        existingScenario.UserId = generalAreaIds.Contains(areaId) ? existingScenario.UserId : userId;
                        existingScenario.AreaId = generalAreaIds.Contains(areaId) ? existingScenario.AreaId : areaId;

                        _context.Entry(existingScenario).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                }
                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, Scenario);
            }
        }

        //public async Task<DbResult<Scenario>> UpdateScenarioPostman(long id)
        //{
        //    Scenario Scenario = null;
        //    try
        //    {
        //        var scenario = await _context.Scenarios.Include(s => s.ScenarioModuleApi).Include(s => s.Conditions).FirstOrDefaultAsync(s => s.Id == id);
        //        if (scenario == null)
        //            return await DbResultFailed<Scenario>.Create(message: string.Format(MessageResource.ScenarioNotFound, scenario.Id), failureType: FailureType.NotFound);

        //        scenario.Postman = PostmanGenerator.Generate(scenario, _postmanOptions).ToJson();

        //        _context.Entry(scenario).State = EntityState.Modified;
        //        await _context.SaveChangesAsync();

        //        return await DbResultSuccess<Scenario>.Create(scenario);
        //    }
        //    catch (Exception ex)
        //    {
        //        return await DbResultFailed<Scenario>.Create(message: ex.Message, failureType: FailureType.BadRequest);
        //    }
        //}

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, Scenario entity = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    case 2601:
                        if (ex.Message.Contains("IX_Scenario_Name_ModuleApiId"))
                            result.Message = string.Format(MessageResource.ScenarioNameIsDuplicate, entity?.Name, entity?.ModuleApiId);
                        break;
                    case 547:
                        if (ex.Message.Contains("Condition"))
                            result.Message = MessageResource.ScenarioCanNotBeDeleted;
                        if (ex.Message.Contains("FK_Scenario_ModuleApi_ModuleApiId"))
                            result.Message = string.Format(MessageResource.ScenarioWithModuleApiIdNotFound, entity?.ModuleApiId);
                        break;
                    default:
                        result.Message = ex.Message;
                        break;
                }
            }
            _logger.EntityPersistenceCatch(result.Message, ex);
            return result;
        }

        public async Task<DbResult<Scenario>> ImportScenario(Scenario scenario, long userId, int areaId)
        {
            
            scenario.UserId = userId;
            scenario.AreaId = areaId;
            await _context.Scenarios.AddAsync(scenario);
            await _context.SaveChangesAsync();

            return await DbResultSuccess<Scenario>.Create(scenario);
        }
    }
}
