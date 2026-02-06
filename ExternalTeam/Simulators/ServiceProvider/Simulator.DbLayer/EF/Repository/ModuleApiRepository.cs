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
using Simulator.Shared.Models.PostmanModels;
using Simulator.Shared.Models.Options;
using Simulator.Shared.Helpers;

namespace Simulator.DbLayer.EF.Repository
{
    public class ModuleApiRepository : BaseRepository<ModuleApi>, IModuleApiRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly PostmanOptions _postmanOptions;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly IAreaRepository _areaRepository;

        public ModuleApiRepository(SimulatorDbContext context, ILogger<ModuleApiRepository> logger, IConfiguration configuration, PostmanOptions postmanOptions, IAreaRepository areaRepository)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _postmanOptions = postmanOptions;
            _areaRepository = areaRepository;
        }

        public async Task<DbResult<ModuleApi>> GetModuleApi(long id)
        {
            var existingModuleApi = await _context.ModuleApis.AsNoTracking().Where(m => m.Id == id && m.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingModuleApi == null)
                return await DbResultFailed<ModuleApi>.Create(string.Format(MessageResource.ModuleApiNotFound, id), failureType: FailureType.NotFound);
            _logger.SimulatorEntityPersistence($"ModuleApi with ID:{existingModuleApi?.Id} found");

            return await DbResultSuccess<ModuleApi>.Create(existingModuleApi);
        }

        public async Task<DbResult<ModuleApi>> GetModuleApi(long id, Role role, int areaId)
        {
            var existingModuleApi = role == Role.SuperAdmin
                ? await _context.ModuleApis.Include(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).AsNoTracking().Where(m => m.Id == id && m.State != State.IsDeleted).FirstOrDefaultAsync()
               : await _context.ModuleApis.Include(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).AsNoTracking().Where(m => m.Id == id && m.AreaId == areaId && m.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingModuleApi == null)
                return await DbResultFailed<ModuleApi>.Create(string.Format(MessageResource.ModuleApiNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"ModuleApi with ID:{existingModuleApi?.Id} found");
            return await DbResultSuccess<ModuleApi>.Create(existingModuleApi);
        }

        public async Task<DbResult<Template>> GetModuleApiTemplate(long id, Role role, int areaId)
        {
            var existingModuleApi = role == Role.SuperAdmin
                ? await _context.ModuleApis.Include(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).Include(m => m.Template).AsNoTracking().Where(m => m.Id == id && m.State != State.IsDeleted).FirstOrDefaultAsync()
               : await _context.ModuleApis.Include(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).Include(m => m.Template).AsNoTracking().Where(m => m.Id == id && m.AreaId == areaId && m.State != State.IsDeleted).FirstOrDefaultAsync();

            if (existingModuleApi == null)
                return await DbResultFailed<Template>.Create(string.Format(MessageResource.ModuleApiNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"ModuleApi with ID:{existingModuleApi?.Id} found");
            return await DbResultSuccess<Template>.Create(existingModuleApi.Template);
        }

        public async Task<DbResult<ModuleApi>> GetModuleApi(string moduleApiPath, string moduleName, Role role, int areaId)
        {
            var existingModuleApi = role == Role.SuperAdmin
               ? _context.ModuleApis.Include(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).Include(ma => ma.ApiModule).AsNoTracking().AsEnumerable().Where(m => m.Path?.Trim('/')?.ToLower() == moduleApiPath?.Trim('/')?.ToLower() && m.ApiModule.Name?.Trim('/')?.ToLower() == moduleName.Trim('/')?.ToLower() && m.State != State.IsDeleted).FirstOrDefault()
              : _context.ModuleApis.Include(ma => ma.Scenarios.Where(m => m.State != State.IsDeleted)).Include(ma => ma.ApiModule).AsNoTracking().AsEnumerable().Where(m => m.Path?.Trim('/')?.ToLower() == moduleApiPath?.Trim('/')?.ToLower() && m.ApiModule.Name?.Trim('/')?.ToLower() == moduleName.Trim('/')?.ToLower() && m.State != State.IsDeleted && m.AreaId == areaId).FirstOrDefault();


            if (existingModuleApi == null)
                return await DbResultFailed<ModuleApi>.Create(string.Format(MessageResource.ModuleApiNotFoundByPath, moduleApiPath), failureType: FailureType.NotFound);
            _logger.SimulatorEntityPersistence($"ModuleApi with ID:{existingModuleApi?.Id} found");

            return await DbResultSuccess<ModuleApi>.Create(existingModuleApi);
        }

        public async Task<DbResult<IEnumerable<ModuleApi>>> GetModuleApis(Role role, int areaId)
        {
            //var ModuleApis = await _context.ModuleApis.Where(m => m.State != State.IsDeleted).AsNoTracking().ToListAsync();
            //_logger.SimulatorEntityPersistence($"{ModuleApis?.Count} ModuleApis found");
            //return await DbResultSuccess<IEnumerable<ModuleApi>>.Create(ModuleApis);
            var ModuleApis = role == Role.SuperAdmin
               ? await _context.ModuleApis.Include(ma => ma.ApiModule).Where(m => m.State != State.IsDeleted).AsNoTracking().ToListAsync()
              :  await _context.ModuleApis.Include(ma => ma.ApiModule).Where(m => m.State != State.IsDeleted && m.AreaId == areaId).ToListAsync();
            _logger.SimulatorEntityPersistence($"{ModuleApis?.Count} ModuleApis found");
            return await DbResultSuccess<IEnumerable<ModuleApi>>.Create(ModuleApis);
        }

        public async Task<DbResult<IEnumerable<ModuleApiWithRole>>> GetModuleApisByModuleId(long moduleId, string areaName, int areaId, Role role)
        {
            var module = await _context.Modules.Include(x => x.User).Where(m => m.Id == moduleId && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();

            if (module == null)
                return await DbResultFailed<IEnumerable<ModuleApiWithRole>>.Create(string.Format(MessageResource.ModuleNotFound, moduleId), failureType: FailureType.NotFound);

            var moduleApis = new List<ModuleApi>();
            var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
            if (role == Role.SuperAdmin)
            {
                if (generalAreas.Any(x => x.ToLower() == areaName.ToLower()))
                {
                    moduleApis = await _context.ModuleApis.Include(x => x.User).AsNoTracking().Where(ma => ma.ModuleId == moduleId && ma.AreaId == areaId && ma.State != State.IsDeleted).ToListAsync();
                }
                else
                {
                    return await DbResultFailed<IEnumerable<ModuleApiWithRole>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);
                }
            }
            else
            {
                if (module.AreaId == areaId || module.User.Role == Role.SuperAdmin)
                {
                    var userApis = await _context.ModuleApis.Include(x => x.User).AsNoTracking().Where(ma => ma.ModuleId == moduleId && ma.AreaId == areaId && ma.State != State.IsDeleted).ToListAsync();
                    if (userApis.Any())
                    {
                        moduleApis.AddRange(userApis);
                    }
                    else
                    {
                        foreach (var generalArea in generalAreas)
                            moduleApis.AddRange(await _context.ModuleApis.Include(x => x.User).Include(x => x.Area).Where(x => x.ModuleId == moduleId && x.Area.Name == generalArea && x.State != State.IsDeleted).AsNoTracking().ToListAsync());
                    }
                }
                else
                    return await DbResultFailed<IEnumerable<ModuleApiWithRole>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);
            }

            _logger.SimulatorEntityPersistence($"{moduleApis?.Count} moduleApis for ModuleId:{moduleId} found");

            //  return await DbResultSuccess<IEnumerable<ModuleApi>>.Create(moduleApis);
            var moduleApiWithUserRole = moduleApis.Select(module => ModuleApiWithRole.Create(module));
            return await DbResultSuccess<IEnumerable<ModuleApiWithRole>>.Create(moduleApiWithUserRole);
        }

        public async Task<DbResult<bool>> DeleteModuleApi(long id, Role role, int areaId)
        {
            try
            {
                var existingModuleApi = role == Role.SuperAdmin
                    ? await _context.ModuleApis.Include(m => m.Area).Include(s => s.User).Where(m => m.Id == id && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync()
                    : await _context.ModuleApis.Include(m => m.Area).Include(s => s.User).Where(m => m.Id == id && m.AreaId == areaId && m.State != State.IsDeleted).AsNoTracking().FirstOrDefaultAsync();

                if (existingModuleApi == null)
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ModuleApiNotFound, id), failureType: FailureType.NotFound);

                //_logger.SimulatorEntityPersistence($"ModuleApi with ID:{existingModuleApi?.Id} found for deleting");
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                if (role != Role.SuperAdmin && (existingModuleApi.User.Role == Role.SuperAdmin || generalAreas.Any(x => x.ToLower() == existingModuleApi.Area.Name)))
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDeniedToRemove, id), failureType: FailureType.Forbidden);

                _context.ModuleApis.Remove(existingModuleApi);
                await _context.SaveChangesAsync();

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> UpSertModuleApi(List<ModuleApi> ModuleApis, long userId, int areaId, Role role)
        {
            ModuleApi moduleApi = null;
            try
            {
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                var generalAreaIds = (await _areaRepository.GetGeneralAreaIds(generalAreas))?.ResultData;
                foreach (var m in ModuleApis)
                {
                    moduleApi = m;
                    if (moduleApi.Id == 0)
                    {
                        moduleApi.UserId = userId;
                        moduleApi.AreaId = areaId;
                        await _context.ModuleApis.AddAsync(moduleApi);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var existingModuleApi = await _context.ModuleApis.Where(m => m.Id == moduleApi.Id && m.State != State.IsDeleted).FirstOrDefaultAsync();
                        if (existingModuleApi == null)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ModuleApiNotFound, moduleApi.Id), failureType: FailureType.NotFound);

                        if (role != Role.SuperAdmin && existingModuleApi.AreaId != areaId)
                            return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);

                        existingModuleApi.Name = moduleApi.Name;
                        existingModuleApi.Description = moduleApi.Description;
                        existingModuleApi.Path = moduleApi.Path;
                        existingModuleApi.ContentType = moduleApi.ContentType;
                        existingModuleApi.HttpMethod = moduleApi.HttpMethod;
                        existingModuleApi.SoapAction = moduleApi.SoapAction;
                        existingModuleApi.SuccessHttpStatusCode = moduleApi.SuccessHttpStatusCode;
                        existingModuleApi.FailedHttpStatusCode = moduleApi.FailedHttpStatusCode;
                        existingModuleApi.SuccessBody = moduleApi.SuccessBody;
                        existingModuleApi.FailedBody = moduleApi.FailedBody;
                        existingModuleApi.SuccessHeaders = moduleApi.SuccessHeaders;
                        existingModuleApi.FailedHeaders = moduleApi.FailedHeaders;
                        existingModuleApi.TimeOut = moduleApi.TimeOut;
                        existingModuleApi.State = moduleApi.State;
                        existingModuleApi.ModuleId = moduleApi.ModuleId;
                        existingModuleApi.ExecuteMode = moduleApi.ExecuteMode;
                        existingModuleApi.UserId = generalAreaIds.Contains(areaId) ? existingModuleApi.UserId : userId;
                        existingModuleApi.AreaId = generalAreaIds.Contains(areaId) ? existingModuleApi.AreaId : areaId;
                        existingModuleApi.UniqueIdentifier = moduleApi.UniqueIdentifier;
                        existingModuleApi.PrivateKey = moduleApi.PrivateKey;
                        existingModuleApi.PublicKey = moduleApi.PublicKey;
                        existingModuleApi.PublicKeyPem = moduleApi.PublicKeyPem;
                        existingModuleApi.PrivateKeyPem = moduleApi.PrivateKeyPem;
                        existingModuleApi.TemplateId = moduleApi.TemplateId;
                        existingModuleApi.GeneralKey = moduleApi.GeneralKey;



                        _context.Entry(existingModuleApi).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                }
                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, moduleApi);
            }
        }

        public Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec)
        {
            return Task.Run(() => moduleQuery.SelectMany(m => m.ModuleApis)?
                    .AsEnumerable()
                    .Where(a => (a.Path?.Trim('/')?.Split('?')?.FirstOrDefault()?.ToLower() ?? string.Empty) == reqSpec.Path.ToLower())
                    .Where(a => string.IsNullOrWhiteSpace(reqSpec.SoapAction) || string.Equals(a.SoapAction, reqSpec.SoapAction, StringComparison.OrdinalIgnoreCase))?.ToList());
        }

        public Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec, int areaId)
        {
            return Task.Run(() => moduleQuery.SelectMany(m => m.ModuleApis.Where(ma => ma.AreaId == areaId))?
                    .AsEnumerable()
                    .Where(a => (a.Path?.Trim('/')?.Split('?')?.FirstOrDefault()?.ToLower() ?? string.Empty) == reqSpec.Path.ToLower())
                    .Where(a => string.IsNullOrWhiteSpace(reqSpec.SoapAction) || string.Equals(a.SoapAction, reqSpec.SoapAction, StringComparison.OrdinalIgnoreCase))?.ToList());
        }

        public Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec, List<int> areaIds)
        {
            return Task.Run(() => moduleQuery.SelectMany(m => m.ModuleApis.Where(ma => areaIds.Contains(ma.AreaId)))?
                    .AsEnumerable()
                    .Where(a => (a.Path?.Trim('/')?.Split('?')?.FirstOrDefault()?.ToLower() ?? string.Empty) == reqSpec.Path.ToLower())
                    .Where(a => string.IsNullOrWhiteSpace(reqSpec.SoapAction) || string.Equals(a.SoapAction, reqSpec.SoapAction, StringComparison.OrdinalIgnoreCase))?.ToList());
        }

        public async Task<DbResult<bool>> SetModuleApiIsDeleted(long moduleApiId)
        {
            try
            {
                var existingModuleApis = await _context.ModuleApis.Where(m => m.Id == moduleApiId && m.State != State.IsDeleted).ToListAsync();

                if (existingModuleApis == null || !existingModuleApis.Any())
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ModuleApiNotFound, moduleApiId), failureType: FailureType.NotFound);

                _logger.SimulatorEntityPersistence($"ModuleApis with ID:{string.Join(',', existingModuleApis?.Select(e => e.Id))} found for deleting");
                foreach (var map in existingModuleApis)
                {
                    map.State = State.IsDeleted;
                    _context.Entry(map).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }

                return await DbResultSuccess<bool>.Create(true);
            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }
        public async Task<DbResult<Postman>> UpdateModuleApiScenariosPostmans(long moduleId)
        {
            try
            {
                //.Include(s => s.Area).ThenInclude(a => a.ApiKeys)
                var moduleApi = await _context.ModuleApis.Include(a => a.ApiModule).Include(a => a.Scenarios).ThenInclude(a => a.Conditions).Include(x => x.Scenarios).ThenInclude(s => s.Area).ThenInclude(a => a.ApiKeys).AsNoTracking().FirstOrDefaultAsync(a => a.Id == moduleId);

                if (moduleApi == null)
                    return await DbResultFailed<Postman>.Create(rsCode: 404, message: string.Format(MessageResource.ModuleApiNotFound, moduleId), failureType: FailureType.NotFound);

                if (moduleApi.Scenarios == null || !moduleApi.Scenarios.Any())
                    return await DbResultFailed<Postman>.Create(rsCode: 404, message: string.Format(MessageResource.ScenarioModuleAndModuleApiNotFound, moduleId, moduleApi.Id), failureType: FailureType.NotFound);

                if (!moduleApi.Scenarios.SelectMany(s => s.Conditions).Any())
                    return await DbResultFailed<Postman>.Create(rsCode: 404, message: "There are not exist any Condiotion for this ModuleApi", failureType: FailureType.NotFound);

                var postmanData = new Postman();
                for (int i = 0; i < moduleApi.Scenarios.Count; i++)
                {
                    var postman = PostmanGenerator.Generate(moduleApi.Scenarios[i], _postmanOptions);
                    moduleApi.Scenarios[i].Postman = PostmanGenerator.Generate(moduleApi.Scenarios[i], _postmanOptions).ToJson();
                    _context.Entry(moduleApi.Scenarios[i]).State = EntityState.Modified;
                    if (i == 0)
                        postmanData.Info = postman.Info;
                    postmanData.Item.AddRange(postman.Item);
                }
                await _context.SaveChangesAsync();

                return await DbResultSuccess<Postman>.Create(postmanData);
            }
            catch (Exception ex)
            {
                return await DbResultFailed<Postman>.Create(message: ex.Message, failureType: FailureType.BadRequest);
            }
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, ModuleApi entity = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    case 2601:
                        if (ex.Message.Contains("IX_ModuleApi_Name_ModuleId"))
                            result.Message = string.Format(MessageResource.ModuleApiNameIsDuplicate, entity?.Name, entity?.ModuleId);
                        if (ex.Message.Contains("IX_ModuleApi_Path_UniqueIdentifier_HttpMethod_ContentType"))
                            result.Message = string.Format(MessageResource.ModuleApiIdentifierMustBeUnique);
                        break;
                    case 547:
                        if (ex.Message.Contains("Scenario"))
                            result.Message = MessageResource.ModuleApiCanNotBeDeleted;
                        if (ex.Message.Contains("FK_ModuleApi_Module_ModuleId"))
                            result.Message = string.Format(MessageResource.ModuleWithModuleIdNotFound, entity?.ModuleId);
                        break;
                    default:
                        result.Message = ex.Message;
                        break;
                }
            }
            _logger.EntityPersistenceCatch(result.Message, ex);
            return result;
        }

        public async Task<DbResult<ModuleApi>> ImportModuleApi(ModuleApi moduleApi)
        {
            await _context.ModuleApis.AddAsync(moduleApi);
            await _context.SaveChangesAsync();
                 
            return await DbResultSuccess<ModuleApi>.Create(moduleApi);
        }

        public async Task<DbResult<IEnumerable<ModuleApi>>> ExportModuleApisByModuleId(long moduleId) 
        {
            var moduleApis = await _context.ModuleApis.Include(x => x.Scenarios).ThenInclude(x=>x.Conditions).Where(m => m.ModuleId == moduleId && m.State != State.IsDeleted).AsNoTracking().ToListAsync();

            if (moduleApis == null)
                return await DbResultFailed<IEnumerable<ModuleApi>>.Create(string.Format(MessageResource.ModuleNotFound, moduleId), failureType: FailureType.NotFound);

            return await DbResultSuccess<IEnumerable<ModuleApi>>.Create(moduleApis);
        }
    }
}
