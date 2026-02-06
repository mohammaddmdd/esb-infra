using Simulator.Shared.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Enums;
using Microsoft.Extensions.Configuration;
using Simulator.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models.Models.ORMModels;
using Simulator.Shared.Models.Options;
using System;
using Newtonsoft.Json;
using Simulator.Shared.Resources;

namespace Simulator.Business
{
    public class ModuleBusiness : IModuleBusiness
    {
        private readonly IModuleRepository _moduleRepository;
        private readonly IModuleApiRepository _moduleApiRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMemoryCacheManager _memoryCacheHelper;
        private readonly IConfiguration _configuration;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly DbConnectionOptions _dbConnectionOptions;

        public ModuleBusiness(IModuleRepository moduleRepository,
        IUserRepository userRepository, IMemoryCacheManager memoryCacheHelper, IConfiguration configuration, IDataBaseEngineHandler dataBaseEngineHandler, DbConnectionOptions dbConnectionOptions, IModuleApiRepository moduleApiRepository)
        {
            _moduleRepository = moduleRepository;
            _moduleApiRepository = moduleApiRepository;
            _memoryCacheHelper = memoryCacheHelper;
            _userRepository = userRepository;
            _configuration = configuration;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _dbConnectionOptions = dbConnectionOptions;
        }

        public async Task<ApiResult<ModuleModels.Index>> GetModule(long id)
        {
            var result = await _moduleRepository.GetModule(id);
            if (result.IsSuccess)
                return await ApiResultSuccess<ModuleModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ModuleModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Module>).FailureType);
        }

        public async Task<ApiResult<ModuleModels.Index>> GetModule(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _moduleRepository.GetModule(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<ModuleModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ModuleModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Module>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ModuleModels.Index>>> GetModules()
        {
            var result = await _moduleRepository.GetModules();
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ModuleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ModuleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Module>>).FailureType);
        }

        public async Task<ApiResult<bool>> DeleteModule(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var existenceResult = await _moduleRepository.GetModule(id, role, areaId);

            var result = await _moduleRepository.DeleteModule(id, areaId, role);
            if (result.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                    if (existenceResult.ResultData?.ModuleApis != null && existenceResult.ResultData.ModuleApis.Any())
                        foreach (var api in existenceResult.ResultData.ModuleApis)
                        {
                            await _memoryCacheHelper.DeleteSimulatedRequest($"{api.Path}#{api.HttpMethod}#{api.SoapAction}");
                        }
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<bool>> UpSertModule(List<ModuleModels.UpSert> modules, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var username = request.GetClaimUsername();
            var dbModules = modules.Select(m => m.ToDb()).ToList();
            var user = await _userRepository.GetUser(username);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

            var result = await _moduleRepository.UpSertModule(dbModules, user.ResultData.Id, areaId, role);
            if (result.IsSuccess)
                return await ApiResultSuccess<bool>.Create(true);
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        //public async Task<ApiResult<IEnumerable<ModuleModels.Index>>> GetModules(long id, HttpRequest request)
        //{
        //    var role = request.GetClaimUserRole();
        //    var areaId = request.GetClaimUserArea();
        //    var result = await _moduleRepository.GetModules(id, role, areaId);
        //    if (result.IsSuccess)
        //        return await ApiResultSuccess<IEnumerable<ModuleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
        //    return await ApiResultFailed<IEnumerable<ModuleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Module>>).FailureType);
        //}
        public async Task<ApiResult<IEnumerable<ModuleWithRoleModels.Index>>> GetModules(HttpRequest request)
        {
            var areaName = request.GetClaimUserAreaName();
            var areaId = request.GetClaimUserArea();
            var role = request.GetClaimUserRole();
            var result = await _moduleRepository.GetModules(areaName, areaId, role);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ModuleWithRoleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()));
            return await ApiResultFailed<IEnumerable<ModuleWithRoleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ModuleWithUserRole>>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ModuleModels.Index>>> GetModulesByUserId(long userId)
        {
            var result = await _moduleRepository.GetModulesByUserId(userId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ModuleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ModuleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Module>>).FailureType);
        }

        public async Task<ApiResult<bool>> InquirySimulateEsb(string path, HttpRequest request)
        {
            try
            {
                var role = request.GetClaimUserRole();
                var areaId = request.GetClaimUserArea();
                var username = request.GetClaimUsername();
                var user = await _userRepository.GetUser(username);
                if (user == null)
                    return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

                path = path.Trim('/').Trim();

                try
                {
                    path = new Uri(path).LocalPath.Trim('/');
                }
                catch (Exception)
                {

                }

                var pathArray = path.Split('/');

                if (pathArray.Count() < 2)
                    return await ApiResultFailed<bool>.Create(message: MessageResource.PathIsNotValid);

                var moduleName = pathArray.FirstOrDefault();

                var module = await _moduleRepository.GetModule(moduleName, role, areaId);
                var moduleApi = await _moduleApiRepository.GetModuleApi(path, moduleName, role, areaId);

                if (module.ResultData == null)
                {
                    var simulate = await ExecuteEsbDbRequest(path);
                    if (simulate != null && simulate.Any())
                    {
                        var simulatedModule = Module.SetNewESB(simulate, areaId, user.ResultData.Id, path);
                        var result = await _moduleRepository.UpSertModule(new List<Module>() { simulatedModule }, user.ResultData.Id, areaId, role);
                        if (!result.IsSuccess)
                            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);

                        return await ApiResultSuccess<bool>.Create(true);
                    }
                    else
                        return await ApiResultFailed<bool>.Create(message: MessageResource.SimulationNotFound);
                }

                if (moduleApi.ResultData == null)
                {
                    var simulate = await ExecuteEsbDbRequest(path);
                    if (simulate != null && simulate.Any())
                    {
                        var simulatedModule = Module.SetUpdateESB(simulate, module.ResultData, areaId, user.ResultData.Id, path);
                        var moduleResult = await _moduleRepository.UpSertModule(new List<Module>() { simulatedModule }, user.ResultData.Id, areaId, role);
                        DbResult<bool> moduleApiResult;
                        if (moduleResult.IsSuccess)
                        {
                            moduleApiResult = await _moduleApiRepository.UpSertModuleApi(simulatedModule.ModuleApis.Where(ma => ma.Id == 0).ToList(), user.ResultData.Id, areaId, role);
                            if (moduleApiResult.IsSuccess)
                                return await ApiResultSuccess<bool>.Create(true);
                            else
                                return await ApiResultFailed<bool>.Create(moduleApiResult.Message, moduleApiResult.RsCode, failureType: (moduleApiResult as DbResultFailed<bool>).FailureType);
                        }
                        else
                            return await ApiResultFailed<bool>.Create(moduleResult.Message, moduleResult.RsCode, failureType: (moduleResult as DbResultFailed<bool>).FailureType);
                    }
                    else
                        return await ApiResultFailed<bool>.Create(message: MessageResource.SimulationNotFound);
                }

                return await ApiResultFailed<bool>.Create(rsCode: 2, message: MessageResource.SimulationExists);
            }
            catch (Exception ex)
            {
                return await ApiResultFailed<bool>.Create(message: ex.Message);
            }
        }

        public async Task<ApiResult<bool>> SimulateESB(string path, HttpRequest request)
        {
            try
            {
                var role = request.GetClaimUserRole();
                var areaId = request.GetClaimUserArea();
                var username = request.GetClaimUsername();
                var user = await _userRepository.GetUser(username);
                if (user == null)
                    return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

                path = path.Trim('/').Trim();

                try
                {
                    path = new Uri(path).LocalPath.Trim('/');
                }
                catch (Exception)
                {

                }

                var pathArray = path.Split('/');

                if (pathArray.Count() < 2)
                    return await ApiResultFailed<bool>.Create(message: MessageResource.PathIsNotValid);

                var moduleName = pathArray.FirstOrDefault();

                var module = await _moduleRepository.GetModule(moduleName, role, areaId);
                var moduleApi = await _moduleApiRepository.GetModuleApi(path, moduleName, role, areaId);

                if (module.ResultData == null || moduleApi.ResultData == null)
                    return await ApiResultFailed<bool>.Create(message: MessageResource.InquireAgain, failureType: FailureType.NotFound);

                var deleteModule = await _moduleRepository.DeleteModuleApiAndDependencies(moduleApi);
                if (deleteModule.IsSuccess)
                {
                    var simulate = await ExecuteEsbDbRequest(path);
                    if (simulate != null && simulate.Any())
                    {
                        var updatedModule = await _moduleRepository.GetModule(module.ResultData.Id, role, areaId);
                        var simulatedModule = Module.SetUpdateESB(simulate, updatedModule.ResultData, areaId, user.ResultData.Id, path);
                        var moduleResult = await _moduleRepository.UpSertModule(new List<Module>() { simulatedModule }, user.ResultData.Id, areaId, role);
                        DbResult<bool> moduleApiResult;
                        if (moduleResult.IsSuccess)
                        {
                            moduleApiResult = await _moduleApiRepository.UpSertModuleApi(simulatedModule.ModuleApis.Where(ma => ma.Id == 0).ToList(), user.ResultData.Id, areaId, role);
                            if (moduleApiResult.IsSuccess)
                                return await ApiResultSuccess<bool>.Create(true);
                            else
                                return await ApiResultFailed<bool>.Create(moduleApiResult.Message, moduleApiResult.RsCode, failureType: (moduleApiResult as DbResultFailed<bool>).FailureType);
                        }
                        else
                            return await ApiResultFailed<bool>.Create(moduleResult.Message, moduleResult.RsCode, failureType: (moduleResult as DbResultFailed<bool>).FailureType);
                    }
                    else
                        return await ApiResultFailed<bool>.Create(message: MessageResource.SimulationNotFound);
                }
                return await ApiResultFailed<bool>.Create();
            }
            catch (Exception ex)
            {
                return await ApiResultFailed<bool>.Create(message: ex.Message);
            }
        }

        public async Task<ApiResult<bool>> InquirySimulateThirdParty(string path, HttpRequest request)
        {
            try
            {
                var role = request.GetClaimUserRole();
                var areaId = request.GetClaimUserArea();
                var username = request.GetClaimUsername();
                var user = await _userRepository.GetUser(username);
                if (user == null)
                    return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

                path = path.Trim('/').Trim();

                Uri pathUri;
                try
                {
                    pathUri = new Uri(path);
                }
                catch (Exception)
                {
                    return await ApiResultFailed<bool>.Create(message: MessageResource.PathIsNotValid);
                }

                var moduleApiPath = pathUri.LocalPath.Trim('/');

                var module = await _moduleRepository.GetModule(path, role, areaId);
                var moduleApi = await _moduleApiRepository.GetModuleApi(moduleApiPath, path, role, areaId);

                if (module.ResultData == null)
                {
                    var simulate = await ExecuteThirdPartyDbRequest(path);
                    if (simulate != null && simulate.Any())
                    {
                        var simulatedModule = Module.SetNewThirdParty(simulate, areaId, user.ResultData.Id, path);
                        var result = await _moduleRepository.UpSertModule(new List<Module>() { simulatedModule }, user.ResultData.Id, areaId, role);
                        if (!result.IsSuccess)
                            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);

                        return await ApiResultSuccess<bool>.Create(true);
                    }
                    else
                        return await ApiResultFailed<bool>.Create(message: MessageResource.SimulationNotFound);
                }

                if (moduleApi.ResultData == null)
                {
                    var simulate = await ExecuteThirdPartyDbRequest(path);
                    if (simulate != null && simulate.Any())
                    {
                        var simulatedModule = Module.SetUpdateThirdParty(simulate, module.ResultData, areaId, user.ResultData.Id, path);
                        var moduleResult = await _moduleRepository.UpSertModule(new List<Module>() { simulatedModule }, user.ResultData.Id, areaId, role);
                        DbResult<bool> moduleApiResult;
                        if (moduleResult.IsSuccess)
                        {
                            moduleApiResult = await _moduleApiRepository.UpSertModuleApi(simulatedModule.ModuleApis.Where(ma => ma.Id == 0).ToList(), user.ResultData.Id, areaId, role);
                            if (moduleApiResult.IsSuccess)
                                return await ApiResultSuccess<bool>.Create(true);
                            else
                                return await ApiResultFailed<bool>.Create(moduleApiResult.Message, moduleApiResult.RsCode, failureType: (moduleApiResult as DbResultFailed<bool>).FailureType);
                        }
                        else
                            return await ApiResultFailed<bool>.Create(moduleResult.Message, moduleResult.RsCode, failureType: (moduleResult as DbResultFailed<bool>).FailureType);
                    }
                    else
                        return await ApiResultFailed<bool>.Create(message: MessageResource.SimulationNotFound);
                }

                return await ApiResultFailed<bool>.Create(rsCode: 2, message: MessageResource.SimulationExists);
            }
            catch (Exception ex)
            {
                return await ApiResultFailed<bool>.Create(message: ex.Message);
            }
        }

        public async Task<ApiResult<bool>> SimulateThirdParty(string path, HttpRequest request)
        {
            try
            {
                var role = request.GetClaimUserRole();
                var areaId = request.GetClaimUserArea();
                var username = request.GetClaimUsername();
                var user = await _userRepository.GetUser(username);
                if (user == null)
                    return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

                path = path.Trim('/').Trim();

                Uri pathUri;
                try
                {
                    pathUri = new Uri(path);
                }
                catch (Exception)
                {
                    return await ApiResultFailed<bool>.Create(message: MessageResource.PathIsNotValid);
                }

                var moduleApiPath = pathUri.LocalPath.Trim('/');

                var module = await _moduleRepository.GetModule(path, role, areaId);
                var moduleApi = await _moduleApiRepository.GetModuleApi(moduleApiPath, path, role, areaId);

                if (module.ResultData == null || moduleApi.ResultData == null)
                    return await ApiResultFailed<bool>.Create(message: MessageResource.InquireAgain, failureType: FailureType.NotFound);

                var deleteModule = await _moduleRepository.DeleteModuleApiAndDependencies(moduleApi);
                if (deleteModule.IsSuccess)
                {
                    var simulate = await ExecuteThirdPartyDbRequest(path);
                    if (simulate != null && simulate.Any())
                    {
                        var updatedModule = await _moduleRepository.GetModule(module.ResultData.Id, role, areaId);
                        var simulatedModule = Module.SetUpdateThirdParty(simulate, updatedModule.ResultData, areaId, user.ResultData.Id, path);
                        var moduleResult = await _moduleRepository.UpSertModule(new List<Module>() { simulatedModule }, user.ResultData.Id, areaId, role);
                        DbResult<bool> moduleApiResult;
                        if (moduleResult.IsSuccess)
                        {
                            moduleApiResult = await _moduleApiRepository.UpSertModuleApi(simulatedModule.ModuleApis.Where(ma => ma.Id == 0).ToList(), user.ResultData.Id, areaId, role);
                            if (moduleApiResult.IsSuccess)
                                return await ApiResultSuccess<bool>.Create(true);
                            else
                                return await ApiResultFailed<bool>.Create(moduleApiResult.Message, moduleApiResult.RsCode, failureType: (moduleApiResult as DbResultFailed<bool>).FailureType);
                        }
                        else
                            return await ApiResultFailed<bool>.Create(moduleResult.Message, moduleResult.RsCode, failureType: (moduleResult as DbResultFailed<bool>).FailureType);
                    }
                    else
                        return await ApiResultFailed<bool>.Create(message: MessageResource.SimulationNotFound);
                }
                return await ApiResultFailed<bool>.Create();
            }
            catch (Exception ex)
            {
                return await ApiResultFailed<bool>.Create(message: ex.Message);
            }
        }

        private async Task<List<ModuleModels.Simulate>> ExecuteEsbDbRequest(string path)
        {
            var pathArray = path.Trim('/').Split('/');
            var request = DbRequestModel.Create(
                 connectionName: _dbConnectionOptions.SqlConnections.First().Name,
                 timeOut: _dbConnectionOptions.InquiryTrxTimeOutCommand,
                 maxRetryCount: _dbConnectionOptions.InquiryTrxMaxRetryCountExecute,
                 commandText: CreateESBQuery(),
                 parameters: new Dictionary<string, object>()
                 {
                     { "ModuleSection", pathArray.FirstOrDefault() },
                     { "ApiUrl", path.Trim('/').Replace(pathArray.FirstOrDefault(), string.Empty).Trim('/') },
                 },
                 dbKind: (DbKind)Enum.Parse(typeof(DbKind), _dbConnectionOptions.ESBTrustDbKind),
                 commandOperator: DbCommandOperator.QueryAsync,
                 useSingletonConnection: _dbConnectionOptions.ESBTrustConnectionIsSingleton
             );

            var queryResult = (await _dataBaseEngineHandler.ComputeAsync(request)).ToJson();
            var result = JsonConvert.DeserializeObject<List<ModuleModels.Simulate>>(queryResult);
            return result;
        }

        private async Task<List<ModuleModels.Simulate>> ExecuteThirdPartyDbRequest(string path)
        {
            var request = DbRequestModel.Create(
                 connectionName: _dbConnectionOptions.SqlConnections.First().Name,
                 timeOut: _dbConnectionOptions.InquiryTrxTimeOutCommand,
                 maxRetryCount: _dbConnectionOptions.InquiryTrxMaxRetryCountExecute,
                 commandText: CreateThirdPartyQuery(),
                 parameters: new Dictionary<string, object>()
                 {
                     { "Path", path.Trim('/') },
                 },
                 dbKind: (DbKind)Enum.Parse(typeof(DbKind), _dbConnectionOptions.ESBTrustDbKind),
                 commandOperator: DbCommandOperator.QueryAsync,
                 useSingletonConnection: _dbConnectionOptions.ESBTrustConnectionIsSingleton
             );

            var queryResult = (await _dataBaseEngineHandler.ComputeAsync(request)).ToJson();
            var result = JsonConvert.DeserializeObject<List<ModuleModels.Simulate>>(queryResult);
            return result;
        }

        private string CreateESBQuery()
        {
            return @"SELECT	*
FROM	(
			SELECT TOP (1)m.[Name] As ModuleName
			      ,m.[ModuleSection]
			      ,a.ApiName
				  ,a.SoapAction
				  ,a.ApiUrl
				  ,r.RequestBody
				  ,r.ResponseBody
				  ,r.IsSuccessStatusCode
				  ,r.HttpStatusCode
				  ,r.RequestDateTime
				  ,	CASE
						WHEN a.MethodType = 0 THEN 'GET'
						WHEN a.MethodType = 1 THEN 'POST'
						WHEN a.MethodType = 2 THEN 'DELETE'
						WHEN a.MethodType = 3 THEN 'PUT'
						WHEN a.MethodType = 4 THEN 'OPTIONS'
						WHEN a.MethodType = 5 THEN 'HEAD'
						WHEN a.MethodType = 6 THEN 'PATCH'
						WHEN a.MethodType = 7 THEN 'TRACE'
						ELSE 'POST'
					END  As MethodType
			FROM	[dbo].[Modules] As m WITH (NOLOCK)
			INNER JOIN
					[dbo].ModuleApis As a WITH (NOLOCK)
			ON		m.Id = a.ModuleId
			INNER JOIN
					[dbo].RequestLogs As r WITH (NOLOCK)
			ON		m.Id = r.ModuleId
			AND		a.Id = r.ModuleApiId
			WHERE	m.ModuleSection = @ModuleSection
			AND		r.IsSuccessStatusCode = 1
			AND		@ApiUrl = (Select TRIM('/' From TRIM(a.ApiUrl)))
			Order by r.RequestDateTime Desc 
)As success
UNION
SELECT	*
FROM	(
			SELECT TOP (1)m.[Name]
			      ,m.[ModuleSection]
			      ,a.ApiName
				  ,a.SoapAction
				  ,a.ApiUrl
				  ,r.RequestBody
				  ,r.ResponseBody
				  ,r.IsSuccessStatusCode
				  ,r.HttpStatusCode
				  ,r.RequestDateTime
				  ,	CASE
						WHEN a.MethodType = 0 THEN 'GET'
						WHEN a.MethodType = 1 THEN 'POST'
						WHEN a.MethodType = 2 THEN 'DELETE'
						WHEN a.MethodType = 3 THEN 'PUT'
						WHEN a.MethodType = 4 THEN 'OPTIONS'
						WHEN a.MethodType = 5 THEN 'HEAD'
						WHEN a.MethodType = 6 THEN 'PATCH'
						WHEN a.MethodType = 7 THEN 'TRACE'
						ELSE 'POST'
					END  As MethodType
			FROM	[dbo].[Modules] As m WITH (NOLOCK)
			INNER JOIN
					[dbo].ModuleApis As a WITH (NOLOCK)
			ON		m.Id = a.ModuleId
			INNER JOIN
					[dbo].RequestLogs As r WITH (NOLOCK)
			ON		m.Id = r.ModuleId
			AND		a.Id = r.ModuleApiId
			WHERE	m.ModuleSection = @ModuleSection
			AND		r.IsSuccessStatusCode = 0
			AND		@ApiUrl = (Select TRIM('/' From TRIM(a.ApiUrl)))
			Order by r.RequestDateTime Desc 
		)As failed";
        }

        private string CreateThirdPartyQuery()
        {
            return @"Select	*
From	(
			Select TOP (1)
			ResponseBody,
			HttpStatusCode,
			RequestBody,
			EndPointUrl as ApiUrl
			From [Transaction].[EndpointRequestLogs] With (nolock)
			Where	@Path = (Select TRIM('/' From TRIM(EndPointUrl)))
			And		HttpStatusCode = 200
			Order by	InsertedDateTime Desc
		) As Success
Union
Select	*
From	(
			Select TOP (1)
			ResponseBody,
			HttpStatusCode,
			RequestBody,
			EndPointUrl as ApiUrl
			From [Transaction].[EndpointRequestLogs] With (nolock)
			Where	@Path = (Select TRIM('/' From TRIM(EndPointUrl)))
			And		HttpStatusCode != 200
			Order by	InsertedDateTime Desc
		) As Failed";
        }
    }
}
