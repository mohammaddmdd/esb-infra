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
using Simulator.Shared.Helpers;
using Newtonsoft.Json;
using Simulator.Shared.Models.EncryptionModels;
using Newtonsoft.Json.Linq;

namespace Simulator.DbLayer.EF.Repository
{
    public class ConditionRepository : BaseRepository<Condition>, IConditionRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;

        public ConditionRepository(SimulatorDbContext context, ILogger<ConditionRepository> logger, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<DbResult<Condition>> GetCondition(long id, Role role, int areaId)
        {
            var existingCondition = role == Role.SuperAdmin
               ? await _context.Conditions.Include(c => c.ConditionScenario).AsNoTracking().Where(x => x.Id == id && x.State != State.IsDeleted).FirstOrDefaultAsync()
                : await _context.Conditions.Include(c => c.ConditionScenario).AsNoTracking().Where(x => x.Id == id && x.AreaId == areaId && x.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingCondition == null)
                return await DbResultFailed<Condition>.Create(string.Format(MessageResource.ConditionNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"Condition with ID:{existingCondition?.Id} found");
            return await DbResultSuccess<Condition>.Create(existingCondition);
        }

        public async Task<DbResult<IEnumerable<Condition>>> GetConditions()
        {
            var Conditions = await _context.Conditions.AsNoTracking().Where(c => c.State != State.IsDeleted).ToListAsync();
            _logger.SimulatorEntityPersistence($"{Conditions?.Count} Conditions found");
            return await DbResultSuccess<IEnumerable<Condition>>.Create(Conditions);
        }

        public async Task<DbResult<bool>> DeleteCondition(long scenarioId)
        {
            try
            {
                var existingConditions = await _context.Conditions.Where(m => m.ScenarioId == scenarioId && m.State != State.IsDeleted).ToListAsync();

                if (existingConditions == null || !existingConditions.Any())
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ConditionScenarioNotFound, scenarioId), failureType: FailureType.NotFound);
                _logger.SimulatorEntityPersistence($"Conditions with IDs:{string.Join(',', existingConditions?.Select(s => s.Id))} found for deleting");
                _context.Conditions.RemoveRange(existingConditions);
                await _context.SaveChangesAsync();

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> SetConditionIsDeleted(long scenarioId)
        {
            try
            {
                var existingConditions = await _context.Conditions.Where(m => m.ScenarioId == scenarioId && m.State != State.IsDeleted).ToListAsync();

                if (existingConditions == null || !existingConditions.Any())
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ConditionScenarioNotFound, scenarioId), failureType: FailureType.NotFound);
                _logger.SimulatorEntityPersistence($"Conditions with IDs:{string.Join(',', existingConditions?.Select(s => s.Id))} found for deleting");
                foreach (var cnd in existingConditions)
                {
                    cnd.State = State.IsDeleted;
                    _context.Entry(cnd).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }


                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> RemoveScenarioConditions(long scenarioId)
        {
            try
            {
                var scenarioConditions = (await _context.Scenarios?.Include(s => s.Conditions.Where(m => m.State != State.IsDeleted))?.FirstOrDefaultAsync(s => s.Id == scenarioId && s.State != State.IsDeleted))?.Conditions;
                if (scenarioConditions != null)
                {
                    _context.Conditions.RemoveRange(scenarioConditions);
                    await _context.SaveChangesAsync();
                }
                return await DbResultSuccess<bool>.Create(true);
            }
            catch (Exception ex)
            {
                return TranslateException(ex, null);
            }
        }

        public async Task<DbResult<EncryptionData>> ExtractEncryptionData(long scenarioId)
        {
            var scenarioModulApi = (await _context.Scenarios.Include(s => s.ScenarioModuleApi)?.ThenInclude(a => a.Template)?.FirstOrDefaultAsync(s => s.Id == scenarioId && s.State != State.IsDeleted))?.ScenarioModuleApi;
            return await DbResultSuccess<EncryptionData>.Create(EncryptionData.Set(scenarioModulApi));
        }

        public async Task<DbResult<bool>> AddCondition(Condition condition)
        {
            try
            {
                if (condition.State == null)
                    condition.State = State.Active;

                //if (encData.TemplateKind == TemplateKind.Harim)
                //{
                //    try
                //    {
                //        JObject keyValue = JObject.Parse(condition.KeyValue);

                //        if (keyValue?.Property("trace") != null)
                //        {
                //            keyValue.Property("trace").Remove();
                //        }

                //        if (keyValue?.Property("encOtpRequestData") != null)
                //        {
                //            keyValue.Property("encOtpRequestData").Remove();

                //            var otpReq = JsonConvert.DeserializeObject<OtpRequest>(condition.KeyValue).encOtpRequestData;
                //            condition.PlainText = (keyValue.ToString() + EncryptionHelper.DecryptAes(otpReq, encData.PrivateKeyPem, _logger)).RemoveExtraCharacter();
                //        }
                //    }
                //    catch (Exception)
                //    {
                //    }
                //}

                await _context.Conditions.AddAsync(condition);
                await _context.SaveChangesAsync();
                return await DbResultSuccess<bool>.Create(true);
            }
            catch (Exception ex)
            {
                return TranslateException(ex, condition);
            }
        }

        public async Task<DbResult<IEnumerable<ConditionWithRole>>> GetConditionsByScenarioId(long scenarioId, Role role, string areaName, int areaId)
        {

            //var conditions = await _context.Conditions.AsNoTracking().Include(x => x.User).Include(x => x.ConditionScenario).ThenInclude(x => x.ScenarioModuleApi).Where(c => c.ScenarioId == scenarioId).ToListAsync();
            //_logger.SimulatorEntityPersistence($"{conditions.Count} conditions for ScenarioId:{scenarioId} found");
            //// return await DbResultSuccess<IEnumerable<Condition>>.Create(conditions);
            //var conditionWithUserRole = conditions.Select(c => ConditionWithRole.Create(c));
            //return await DbResultSuccess<IEnumerable<ConditionWithRole>>.Create(conditionWithUserRole);

            var scenario = await _context.Scenarios.Include(x => x.User).Include(x => x.ScenarioModuleApi).ThenInclude(x => x.ApiModule).ThenInclude(x => x.User).Include(x => x.User).Where(m => m.Id == scenarioId && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();
            if (scenario == null)
                return await DbResultFailed<IEnumerable<ConditionWithRole>>.Create(string.Format(MessageResource.ScenarioNotFound, scenarioId), failureType: FailureType.NotFound);
            var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
            var conditions = new List<Condition>();
            if (role == Role.SuperAdmin)
            {
                if (generalAreas.Any(x => x.ToLower() == areaName.ToLower()))
                {
                    conditions = await _context.Conditions.AsNoTracking().Include(x => x.User).Include(x => x.ConditionScenario).ThenInclude(x => x.ScenarioModuleApi).Where(c => c.ScenarioId == scenarioId && c.AreaId == areaId && c.State != State.IsDeleted).ToListAsync();
                }
                else
                {
                    return await DbResultFailed<IEnumerable<ConditionWithRole>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);
                }
            }
            else
            {
                var scenarioUser = await _context.Scenarios.Include(x => x.ScenarioModuleApi).ThenInclude(x => x.User).Where(m => m.Id == scenarioId && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();
                if ((scenario.AreaId == areaId || scenario.User.Role == Role.SuperAdmin) && (scenario.ScenarioModuleApi.AreaId == areaId || scenarioUser.ScenarioModuleApi.User.Role == Role.SuperAdmin) && (scenario.ScenarioModuleApi.ApiModule.AreaId == areaId || scenario.ScenarioModuleApi.ApiModule.User.Role == Role.SuperAdmin))
                {
                    conditions = await _context.Conditions.AsNoTracking().Include(x => x.User).Include(x => x.ConditionScenario).ThenInclude(x => x.ScenarioModuleApi).Where(c => c.ScenarioId == scenarioId && c.State != State.IsDeleted).ToListAsync();
                }
                else
                    return await DbResultFailed<IEnumerable<ConditionWithRole>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);
            }
            _logger.SimulatorEntityPersistence($"{conditions?.Count} moduleApis for ScenarioId:{scenarioId} found");

            //  return await DbResultSuccess<IEnumerable<ModuleApi>>.Create(moduleApis);
            var conditionsWithUserRole = conditions.Select(sc => ConditionWithRole.Create(sc));
            return await DbResultSuccess<IEnumerable<ConditionWithRole>>.Create(conditionsWithUserRole);
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, Condition entity = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    case 2601:
                        if (ex.Message.Contains("IX_Condition_ScenarioId_Description"))
                            result.Message = string.Format(MessageResource.ConditionNameIsDuplicate, entity?.Description, entity?.ScenarioId);
                        break;
                    case 547:
                        if (ex.Message.Contains("FK_Condition_Condition_ParentId"))
                            result.Message = string.Format(MessageResource.ConditionCanNotBeDeleted);
                        if (ex.Message.Contains("FK_Condition_Scenario_ScenarioId"))
                            result.Message = string.Format(MessageResource.ConditionWithScenarioIdNotFound, entity?.ScenarioId);
                        break;
                    default:
                        result.Message = ex.Message;
                        break;
                }
            }
            return result;
        }

        public async Task<DbResult<bool>> ImportCondition(Condition condition, long userId, int areaId)
        {
            try
            {
                condition.UserId = userId;
                condition.AreaId = areaId;
                await _context.Conditions.AddAsync(condition);
                await _context.SaveChangesAsync();

                return await DbResultSuccess<bool>.Create(true);
            }
            catch (Exception ex)
            {
                return TranslateException(ex, condition);
            }
        }
    }
}
