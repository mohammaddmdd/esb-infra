using Simulator.Shared.Models.TemplateModels;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.EntityModels;
using ServiceBus.ApiGateway.Core.Business;
using Simulator.Shared.Models.CacheModels;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using System.Collections.Generic;
using Simulator.Shared.Helpers;
using Simulator.Shared.Models;
using System.Threading.Tasks;
using Simulator.Shared.Enums;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;

namespace Simulator.Business
{
    public class RequestManager : IRequestManager
    {
        private HarimTemplate _harimTemplate;
        private ManaTemplate _manaTemplate;
        private SahandTemplate _sahandTemplate;

        private readonly IModuleRepository _moduleRepository;
        private readonly IModuleApiRepository _moduleApiRepository;
        private readonly IAreaRepository _areaRepository;
        private readonly IConditionHelper _conditionHelper;
        private readonly IRequestHelper _requestHelper;
        private readonly IResponseHelper _responseHelper;
        private readonly IMemoryCacheManager _memoryCacheHelper;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly IHarimBusiness _harimBusiness;
        private readonly IHarimHandler _harimHandler;
        private readonly IManaHandler _manaHandler;
        private readonly ISahandHandler _sahandHandler;
        private readonly ISwitchTripleDesCryptography _switchTripleDesCryptography;
        //private readonly HarimOptions _harimOptions;

        public RequestManager(IModuleRepository moduleRepository, IModuleApiRepository moduleApiRepository, IAreaRepository areaRepository, IConditionHelper conditionHelper,
            IRequestHelper requestHelper, IResponseHelper responseHelper, IMemoryCacheManager memoryCacheHelper, ILogger<RequestManager> logger, IManaHandler manaHandler,
            IConfiguration configuration, IHarimBusiness harimBusiness, IHarimHandler harimHandler, ISahandHandler sahandHandler, ISwitchTripleDesCryptography switchTripleDesCryptography)
        {
            _moduleRepository = moduleRepository;
            _moduleApiRepository = moduleApiRepository;
            _conditionHelper = conditionHelper;
            _requestHelper = requestHelper;
            _responseHelper = responseHelper;
            _memoryCacheHelper = memoryCacheHelper;
            _logger = logger;
            _manaHandler = manaHandler;
            _sahandHandler = sahandHandler;
            _configuration = configuration;
            _areaRepository = areaRepository;
            _harimBusiness = harimBusiness;
            _harimHandler = harimHandler;
            _switchTripleDesCryptography = switchTripleDesCryptography;
        }

        public async Task CheckRouting(RequestContext httpContext)
        {
            var apiKey = httpContext.Request.Headers["ApiKey"];
            var searchInGeneral = false;

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                if (_configuration.ToBool("SearchInGeneral"))
                {
                    searchInGeneral = true;
                }
                else
                {
                    _responseHelper.SetFailedResponse(httpContext);
                    _logger.SimulatedContent($"ApiKey header not found");
                    return;
                }
            }

            var reqSpec = await ExtractRequestSpec(httpContext);

            _logger.SimulatorInputContent($"Incoming Http request Method is: '{reqSpec.HttpMethod}'");
            _logger.SimulatorInputContent($"Incoming Http request Body: '{reqSpec.Body}'");
            _logger.SimulatorInputContent($"Incoming Http request QueryString: '{reqSpec.QueryString}'");
            _logger.SimulatorInputContent($"Incoming Http request ContentType: '{httpContext.Request.ContentType}'");
            _logger.SimulatorInputContent($"Try to find conditions for Path: '{reqSpec.Path}', with SOAPAction :'{reqSpec.SoapAction}'");

            int areaId = 0;
            if (!searchInGeneral)
                areaId = (await _areaRepository.GetAreaIdFromApiKey(apiKey)).ResultData;

            var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
            var generalAreaIds = (await _areaRepository.GetGeneralAreaIds(generalAreas)).ResultData;

            var moduleQuery = await GetActiveModules(areaId, generalAreaIds, searchInGeneral);

            var moduleApis = await GetModuleApisByPathAndSoapAction(moduleQuery, reqSpec, areaId, generalAreaIds, searchInGeneral);

            _logger.SimulatedContent($"'{moduleApis.Count}' moduleApis found for path: '{reqSpec.Path}'");

            if (!moduleApis.Any())
            {
                _responseHelper.SetFailedResponse(httpContext);
                _logger.SimulatedContent($"No moduleApi found for path: '{reqSpec.Path}'");
                return;
            }

            var filteredModuleApis = FilterModuleApisBasedOnUniqueIdentifier(moduleApis, httpContext, reqSpec);

            if (filteredModuleApis != null && !filteredModuleApis.Any())
            {
                _responseHelper.SetFailedResponse(httpContext);
                _logger.SimulatedContent($"No filtered moduleApi found for path: '{reqSpec.Path}'");
                return;
            }

            filteredModuleApis ??= moduleApis;

            if (filteredModuleApis.Count == 1)
            {
                var api = filteredModuleApis.FirstOrDefault();
                if (api.ExecuteMode != ExecuteMode.Normal)
                {
                    reqSpec.Body = reqSpec.Body.RemoveExtraCharacter();
                    _logger.SimulatedContent($"Execute mode is {api.ExecuteMode}");
                    await _responseHelper.SetOutPut(httpContext, api);
                    return;
                }
                else if (api.Template != null)
                {
                    var apiTemplate = Enum.Parse<TemplateKind>(api.Template.Kind);
                    if (api.Template != null && apiTemplate == TemplateKind.Harim || apiTemplate == TemplateKind.HarimV1 || apiTemplate == TemplateKind.HarimTosan)
                    {
                        _harimTemplate = JsonConvert.DeserializeObject<HarimTemplate>(api.Template.Content);
                        var headers = new Dictionary<string, string[]>();
                        foreach (var item in httpContext.Request.Headers.Keys)
                        {
                            if (item.ToLower() == "host")
                                httpContext.Request.Headers[item] = _harimTemplate.MainHost;

                            headers.Add(item, httpContext.Request.Headers[item]);
                        }

                        var result = await CheckHarimAuthAndSign(headers, httpContext, reqSpec, api);

                        if (!result)
                            return;
                    }
                    else if (apiTemplate == TemplateKind.Mana)
                    {
                        _manaTemplate = JsonConvert.DeserializeObject<ManaTemplate>(api.Template.Content);
                        var headers = new Dictionary<string, string[]>();
                        foreach (var item in httpContext.Request.Headers.Keys)
                        {
                            if (item.ToLower() == "host")
                                httpContext.Request.Headers[item] = _manaTemplate.MainHost;

                            headers.Add(item, httpContext.Request.Headers[item]);
                        }

                        var result = await CheckManaAuthAndSign(headers, httpContext, reqSpec, api);

                        if (!result)
                            return;
                    }
                    else if (apiTemplate == TemplateKind.Sahand)
                    {
                        _sahandTemplate = JsonConvert.DeserializeObject<SahandTemplate>(api.Template.Content);
                        var headers = new Dictionary<string, string[]>();
                        foreach (var item in httpContext.Request.Headers.Keys)
                        {
                            if (item.ToLower() == "host")
                                httpContext.Request.Headers[item] = _sahandTemplate.MainHost;

                            headers.Add(item, httpContext.Request.Headers[item]);
                        }

                        var result = await CheckSahandAuthAndSign(headers, httpContext, reqSpec, api);

                        if (!result)
                            return;
                    }
                    else if (apiTemplate == TemplateKind.SwitchTripleDes)
                    {
                        var body = Cryptography.HexStringToByteArray(reqSpec.Body.Trim('"'));
                        var decryptMessage = _switchTripleDesCryptography.Decrypt(body);
                        reqSpec.Body = decryptMessage;

                        if (decryptMessage is null)
                            return;
                    }
                }

            }
            else
            {
                var api = filteredModuleApis.FirstOrDefault();
                if (api.Template != null)
                {
                    var apiTemplate = Enum.Parse<TemplateKind>(api.Template.Kind);
                    if (apiTemplate == TemplateKind.SwitchTripleDes)
                    {
                        var body = Cryptography.HexStringToByteArray(reqSpec.Body.Trim('"'));
                        var decryptMessage = _switchTripleDesCryptography.Decrypt(body);
                        reqSpec.Body = decryptMessage;

                        if (decryptMessage is null)
                            return;
                    }
                }
            }

            var moduleAPis = filteredModuleApis.Where(a => a.HttpMethod == reqSpec.HttpMethod).ToList();

            if (moduleAPis != null && !moduleAPis.Any())
            {
                _responseHelper.SetFailedResponse(httpContext);
                _logger.SimulatedContent($"No filtered moduleApi found for path: '{reqSpec.Path}'");
                return;
            }

            if (_configuration.ToBool("UseCache"))
                await _memoryCacheHelper.SetSimulatedRequest(reqSpec, moduleApis);

            await CalculateConditions(moduleAPis, httpContext, reqSpec, areaId, generalAreaIds, searchInGeneral);
        }

        public async Task<List<Module>> GetActiveModules(int areaId, List<int> generalAreaIds, bool searchInGeneral)
        {
            List<Module> result;

            if (!searchInGeneral)
            {
                //result = await _moduleRepository.GetActiveModules(areaId);
                result =await _moduleRepository.GetActiveModules(areaId);
                if (result == null || !result.Any())
                    result = await _moduleRepository.GetActiveModules(generalAreaIds);
            }
            else
                result = await _moduleRepository.GetActiveModules(generalAreaIds);

            return result;
        }

        public async Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec, int areaId, List<int> generalAreaIds, bool searchInGeneral)
        {
            List<ModuleApi> result;

            if (!searchInGeneral)
            {
                result = await _moduleApiRepository.GetModuleApisByPathAndSoapAction(moduleQuery, reqSpec, areaId);
                if (result == null || !result.Any())
                    result = await _moduleApiRepository.GetModuleApisByPathAndSoapAction(moduleQuery, reqSpec, generalAreaIds);
            }
            else
                result = await _moduleApiRepository.GetModuleApisByPathAndSoapAction(moduleQuery, reqSpec, generalAreaIds);

            return result;
        }

        public List<ModuleApi> FilterModuleApisBasedOnUniqueIdentifier(List<ModuleApi> moduleApis, RequestContext httpContext, RequestSpec reqSpec)
        {
            List<ModuleApi> filteredModuleApis = null;
            foreach (var api in moduleApis)
            {
                if (!string.IsNullOrWhiteSpace(api.UniqueIdentifier))
                {
                    _logger.SimulatedContent($"Try to filter {moduleApis.Count} moduleApis base on '{api.UniqueIdentifier}'");

                    filteredModuleApis = new List<ModuleApi>();
                    if (!string.IsNullOrWhiteSpace(reqSpec.QueryString))
                        filteredModuleApis = moduleApis.Where(a => !string.IsNullOrWhiteSpace(a.UniqueIdentifier) && reqSpec.QueryString.Contains(a.UniqueIdentifier, StringComparison.OrdinalIgnoreCase)).ToList();
                    if (!filteredModuleApis.Any())
                        filteredModuleApis = moduleApis.Where(a => !string.IsNullOrWhiteSpace(a.UniqueIdentifier) && reqSpec.Body.Contains(a.UniqueIdentifier, StringComparison.OrdinalIgnoreCase)).ToList();
                    if (!filteredModuleApis.Any())
                        filteredModuleApis = moduleApis.Where(a => !string.IsNullOrWhiteSpace(a.UniqueIdentifier) && httpContext.Request.Headers.Keys.Select(k => k.ToLower()).Contains(a.UniqueIdentifier.ToLower()) ||
                        !string.IsNullOrWhiteSpace(a.UniqueIdentifier) && httpContext.Request.Headers.Values.Select(v => v.ToString().ToLower()).Contains(a.UniqueIdentifier.ToLower())).ToList();
                }
            }

            if (filteredModuleApis == null || !filteredModuleApis.Any())
                return moduleApis.Where(a => string.IsNullOrWhiteSpace(a.UniqueIdentifier)).ToList();
            return filteredModuleApis;
        }

        public async Task CalculateConditions(List<ModuleApi> moduleAPis, RequestContext httpContext, RequestSpec reqSpec, int areaId, List<int> areaIds, bool searchInGeneral)
        {
            List<Scenario> scenarios;

            if (!searchInGeneral)
            {
                scenarios = moduleAPis.SelectMany(a => a.Scenarios.Where(s => s.AreaId == areaId)).ToList();
                if (scenarios == null || !scenarios.Any())
                    scenarios = moduleAPis.SelectMany(a => a.Scenarios.Where(s => areaIds.Contains(s.AreaId))).ToList();
            }
            else
                scenarios = moduleAPis.SelectMany(a => a.Scenarios.Where(s => areaIds.Contains(s.AreaId))).ToList();

            var moduleAPiWithoutCondition = scenarios.SelectMany(s => s.Conditions).ToList();

            if (moduleAPiWithoutCondition == null || !moduleAPiWithoutCondition.Any())
            {
                await _responseHelper.SetOutPut(httpContext, scenarios?.FirstOrDefault());
                return;
            }

            List<Condition> conditions;

            if (!searchInGeneral)
            {
                conditions = scenarios.SelectMany(s => s.Conditions.Where(c => c.AreaId == areaId && c.ParentId == null)).OrderByDescending(c => c.Id).ToList();
                if (conditions == null || !conditions.Any())
                    conditions = scenarios.SelectMany(s => s.Conditions.Where(c => areaIds.Contains(c.AreaId) && c.ParentId == null)).OrderByDescending(c => c.Id).ToList();
            }
            else
                conditions = scenarios.SelectMany(s => s.Conditions.Where(c => areaIds.Contains(c.AreaId) && c.ParentId == null)).OrderByDescending(c => c.Id).ToList();

            if (conditions == null || !conditions.Any())
            {
                _responseHelper.SetFailedResponse(httpContext, message: "Input not simulated");
                _logger.SimulatedContent($"No conditions found for '{reqSpec.Path}'");
                return;
            }

            _logger.SimulatedContent($"{conditions.Count} conditions found for '{reqSpec.Path}'");

            foreach (var item in conditions)
            {
                var body = string.Empty;
                if (item.ConditionScenario.ScenarioModuleApi.Template != null)
                {
                    var templateKind = Enum.Parse<TemplateKind>(item.ConditionScenario.ScenarioModuleApi.Template.Kind);
                    if (templateKind == TemplateKind.Harim || templateKind == TemplateKind.HarimV1 || templateKind == TemplateKind.HarimTosan)
                    {
                        try
                        {
                            HandlerResult<string> dec = null;
                            if (templateKind == TemplateKind.HarimV1)
                                dec = await _harimHandler.CreatePlainRequestBodyV1(reqSpec.Body, _harimTemplate, item.ConditionScenario.ScenarioModuleApi.PrivateKeyPem, _logger);
                            else if (templateKind == TemplateKind.Harim || templateKind == TemplateKind.HarimTosan)
                                dec = await _harimHandler.CreatePlainRequestBodyV2(reqSpec.Body, _harimTemplate, item.ConditionScenario.ScenarioModuleApi.PrivateKeyPem, _logger);

                            if (dec.IsSuccess)
                                body = dec.ResultData;
                            else
                            {
                                var message = item.ConditionScenario.ScenarioModuleApi.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "CryptographyError")?.KeyValue;
                                if (message == null)
                                    message = "CryptographyError";

                                _responseHelper.SetFailedResponse(httpContext, message: message);
                                return;
                            }
                        }
                        catch (Exception)
                        {
                            _responseHelper.SetFailedResponse(httpContext, message: "HarimDecryptionFailed");
                            return;
                        }
                    }
                    else if (templateKind == TemplateKind.Mana)
                    {
                        try
                        {
                            HandlerResult<string> dec = null;
                            if (templateKind == TemplateKind.Mana)
                            {
                                dec = await _manaHandler.CreatePlainRequestBody(reqSpec.Body, _manaTemplate, item.ConditionScenario.ScenarioModuleApi.PrivateKeyPem, _logger);
                            }
                            if (dec.IsSuccess)
                                body = dec.ResultData;
                            else
                            {
                                var message = item.ConditionScenario.ScenarioModuleApi.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "CryptographyError")?.KeyValue;
                                if (message == null)
                                    message = "CryptographyError";

                                _responseHelper.SetFailedResponse(httpContext, message: message);
                                return;
                            }
                        }
                        catch (Exception)
                        {
                            _responseHelper.SetFailedResponse(httpContext, message: "ManaDecryptionFailed");
                            return;
                        }
                    }
                    else
                        reqSpec.Body = reqSpec.Body.RemoveExtraCharacter();
                }
                else
                {
                    _responseHelper.SetFailedResponse(httpContext, message: "TemplateIsNull");
                    _logger.SimulatedContent("TemplateIsNull");
                    return;
                }

                var conditionResult = await _conditionHelper.EvaluateCondition(item, httpContext.Request.Headers, string.IsNullOrWhiteSpace(body) ? reqSpec.Body : body, reqSpec.QueryString, _manaTemplate?.ExceptionHeaders);

                if (!conditionResult) continue;

                if (item.ConditionScenario.ScenarioModuleApi.Template != null)
                {
                    var template = Enum.Parse<TemplateKind>(item.ConditionScenario.ScenarioModuleApi.Template.Kind);
                    if (template == TemplateKind.SwitchTripleDes)
                    {
                        var responseBody = item.ConditionScenario.ResponseBody;
                        byte[] data = Encoding.UTF8.GetBytes(responseBody);                        
                        var encode = _switchTripleDesCryptography.Encrypt(data);
                        var hexString = Cryptography.ByteArrayToHexString(encode);
                        item.ConditionScenario.ResponseBody = hexString;
                    }
                }

                await _responseHelper.SetOutPut(httpContext, item.ConditionScenario);
                return;
            }

            //var taskList = new List<Task>();
            //foreach (var item in conditions)
            //{
            //    taskList.Add(Task.Run(async () =>
            //    {
            //        var conditionResult = await _conditionHelper.EvaluateCondition(item, httpContext.Request.Headers, reqSpec.Body, reqSpec.QueryString);

            //        if (conditionResult)
            //        {
            //            await _responseHelper.SetOutPut(httpContext, item.ConditionScenario);
            //            return;
            //        }
            //    }));
            //}
            //await Task.WhenAll(taskList);

            _logger.SimulatedContent($"No condition matched for path: '{reqSpec.Path}'");
            _responseHelper.SetFailedResponse(httpContext, message: "Input not simulated");
        }

        public async Task CalculateConditions(List<CacheModuleApi> moduleAPis, RequestContext httpContext, RequestSpec reqSpec)
        {
            var moduleAPiWithoutCondition = moduleAPis.SelectMany(a => a.Scenarios.SelectMany(s => s.Conditions)).ToList();

            if (moduleAPiWithoutCondition == null || !moduleAPiWithoutCondition.Any())
            {
                await _responseHelper.SetOutPut(httpContext, moduleAPis.FirstOrDefault()?.Scenarios?.FirstOrDefault());
                return;
            }

            var conditions = moduleAPis.SelectMany(a => a.Scenarios.SelectMany(s => s.Conditions.Where(c => c.ParentId == null))).ToList();

            if (conditions == null || !conditions.Any())
            {
                _responseHelper.SetFailedResponse(httpContext, message: "Input not simulated");
                _logger.SimulatedContent($"No conditions found for '{reqSpec.Path}'");
                return;
            }

            _logger.SimulatedContent($"{conditions.Count} conditions found for '{reqSpec.Path}'");


            foreach (var item in conditions)
            {

                var conditionResult = await _conditionHelper.EvaluateCondition(item.ToEntity(), httpContext.Request.Headers, reqSpec.Body, reqSpec.QueryString);

                if (!conditionResult) continue;

                await _responseHelper.SetOutPut(httpContext, item);
                return;
            }

            //var taskList = new List<Task>();
            //foreach (var item in conditions)
            //{
            //    var conditionResult = false;
            //    taskList.Add(Task.Run(async () =>
            //    {
            //        conditionResult = await _conditionHelper.EvaluateCondition(item.ToEntity(), httpContext.Request.Headers, reqSpec.Body, reqSpec.QueryString);
            //    }));
            //    await Task.WhenAll(taskList);

            //    if (!conditionResult) continue;
            //    await _responseHelper.SetOutPut(httpContext, item);
            //    return;
            //}

            _logger.SimulatedContent($"No condition matched for path: '{reqSpec.Path}'");
            _responseHelper.SetFailedResponse(httpContext, message: "Input not simulated");
        }

        public async Task<RequestSpec> ExtractRequestSpec(RequestContext httpContext)
        {
            var reqPath = httpContext.Request.Path.ToString().Trim('/');
            var reqHttpMethod = httpContext.Request.Method != null ? (HttpMethod)Enum.Parse(typeof(HttpMethod), httpContext.Request.Method, true) : HttpMethod.POST;
            string reqBody = await _requestHelper.ExtractRequestBody(httpContext);
            var reqSoapAction = _requestHelper.ExtractSoapAction(httpContext, reqBody);
            string reqQueryString = _requestHelper.ExtractQueryString(httpContext);

            return RequestSpec.Set(reqPath, reqSoapAction, reqHttpMethod, reqBody, reqQueryString);
        }

        private async Task<bool> CheckHarimAuthAndSign(Dictionary<string, string[]> headers, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api)
        {
            var result = await _harimHandler.CheckHarimAuthAndSign(headers, _harimTemplate.SharedSecret, httpContext, reqSpec, api, _logger);
            if (!result.IsSuccess)
            {
                _responseHelper.SetFailedResponse(httpContext, message: result.Message);
                return false;
            }
            return true;
        }
        private async Task<bool> CheckManaAuthAndSign(Dictionary<string, string[]> headers, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api)
        {
            var result = await _manaHandler.CheckManaAuthAndSign(headers, _manaTemplate.Username, _manaTemplate.Password, httpContext, reqSpec, api, _logger);

            if (!result.IsSuccess)
            {
                _responseHelper.SetFailedResponse(httpContext, message: result.Message);
                return false;
            }
            return true;
        }

        private async Task<bool> CheckSahandAuthAndSign(Dictionary<string, string[]> headers, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api)
        {
            var result = await _sahandHandler.CheckAuthAndSign(headers, _sahandTemplate.Username, _sahandTemplate.SharedSecret, _sahandTemplate.EndPointUri, httpContext, reqSpec, api, _logger);
            if (!result.IsSuccess)
            {
                _responseHelper.SetFailedResponse(httpContext, message: result.Message);
                return false;
            }
            return true;
        }
    }
}