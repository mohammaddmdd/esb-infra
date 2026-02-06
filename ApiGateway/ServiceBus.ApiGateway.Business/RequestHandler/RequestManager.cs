using AutoMapper;
using Jose;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Business.SepahStuff;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Cms;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using Apache.NMS;
using ServiceBus.QueueProvider.Interfaces;
using System.IO.Compression;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;
using System.Reflection;
using Microsoft.Extensions.Caching.Memory;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;
using System.Runtime.ConstrainedExecution;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
	public class RequestManager : IRequestManager
	{
		private readonly BaseContext _context;
		private readonly ISubscriptionThrottleService _subscriptionThrottleService;
		private readonly IBackendCacheService _cacheService;
		private readonly IClientKeyStore _clientKeyStore;
		private readonly ILogger _logger;
		private readonly LogOptions _logOptions;
		private readonly IMapper _mapper;
		private readonly IHarimCryptographyService _cryptographyService;
		private readonly QueueConfiguration _queueConfig;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IRequestCacheService _requestCacheService;
		private readonly object _lifeCycleMonitor = new object();
		private readonly CustomConfigurationRoot _configuration;
		private readonly IActiveMqDynamicHandler _dynamicHandler;
		private readonly IEventBusHandler<string> _eventBusHandler;
		private static readonly SemaphoreSlim GetModuleLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetSubscriptionLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetClientLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim ReqLogLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetApiInputTypeLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetClientBySsoLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetScopeModuleApiLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetCifClientLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetBasicAuthClientWithPassLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetBasicAuthClientLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetClientByIpLock = new SemaphoreSlim(1, 1);
		private static readonly SemaphoreSlim GetClientByIDLock = new SemaphoreSlim(1, 1);

		private readonly List<string> acceptableFileTypes;
		public IMediatorHandler MediatorHandler { get; set; }
		private readonly IFtpWebRequestFactory _ftpWebRequestFactory;
		private readonly FtpConnectionOptions _ftpConnectionOptions;
		private IMemoryCache _memCache;
		private ApiInputTypeDictionary _apiInputTypeDictionary;
		//private readonly ILoggerFactory _loggerFactory;

		public RequestManager(BaseContext context,
			ISubscriptionThrottleService subscriptionThrottleService,
			IBackendCacheService cacheService,
			IClientKeyStore clientKeyStore,
			ILogger<RequestManager> logger,
			LogOptions logOptions,
			IMapper mapper,
			IHarimCryptographyService cryptographyService,
			QueueConfiguration queueConfig,
			IHttpClientFactory httpClientFactory,
			IRequestCacheService requestCacheService,
			CustomConfigurationRoot configuration,
			IActiveMqDynamicHandler dynamicHandler,
			IEventBusHandler<string> eventBusHandler,
			IMediatorHandler mediatorHandler,
			IFtpWebRequestFactory ftpWebRequestFactory,
			FtpConnectionOptions ftpConnectionOptions,
			IMemoryCache memCache,
			ApiInputTypeDictionary apiInputTypeDictionary //LoggerFactory loggerFactory
		)
		{
			_context = context;
			_subscriptionThrottleService = subscriptionThrottleService;
			_cacheService = cacheService;
			_clientKeyStore = clientKeyStore;
			_logger = logger;
			_logOptions = logOptions;
			_mapper = mapper;
			_cryptographyService = cryptographyService;
			_queueConfig = queueConfig;
			_httpClientFactory = httpClientFactory;
			_requestCacheService = requestCacheService;
			_configuration = configuration;
			_dynamicHandler = dynamicHandler;
			_eventBusHandler = eventBusHandler;
			acceptableFileTypes = SystemSettings.RequestManagerOptions.AcceptableFileTypes.ToLower().Split(",").ToList();
			MediatorHandler = mediatorHandler;
			_ftpWebRequestFactory = ftpWebRequestFactory;
			_ftpConnectionOptions = ftpConnectionOptions;
			_memCache = memCache;
			_apiInputTypeDictionary = apiInputTypeDictionary;
			//_loggerFactory = loggerFactory;
		}

		#region RoutingMiddlware

		public async Task<ModuleModel> CheckRouting(RequestResponseModel requestResponse, RequestContext context )
		{
			var requestAction = ModuleActionFactory.Build(context, _logger);
			var (moduleSection, absolutePath) = requestAction.GetSectionAndPath(requestResponse.RequestUri);

			if (string.IsNullOrWhiteSpace(moduleSection))
				throw ServiceBusClientException.ModuleNotFound(moduleSection);

			var requestType = requestAction is RestModuleAction ? ModuleType.Restful : ModuleType.Soap;

			requestResponse.RequestType = requestType.ToString();

			var soapAction = string.Empty;

			if (requestType == ModuleType.Soap)
			{
				soapAction = FillSoapActionHeaderIfEmpty(context, requestResponse.RequestBodyBytes);

				if (string.IsNullOrWhiteSpace(soapAction))
					throw ServiceBusClientException.SoapActionNotFound();

				if (!string.IsNullOrWhiteSpace(soapAction) && soapAction != "\"\"")
				{
					soapAction = soapAction.Trim('/');
					soapAction = soapAction.Split('/').Last();
					soapAction = soapAction.TrimEnd('"');
				}
			}

			if (SystemSettings.RequestManagerOptions.DbType.ToUpper() == "ORACLE")
			{
				soapAction = soapAction.ToLower();
				moduleSection = moduleSection.ToLower();
			}

			var moduleModel = await _cacheService.GetModulePerApiAsync(absolutePath, soapAction, moduleSection, requestResponse?.Module?.RequestModuleApi?.LogState);

			if (moduleModel == null)
			{
				try
				{
					await GetModuleLock.WaitAsync();

					moduleModel = await _cacheService.GetModulePerApiAsync(absolutePath, soapAction, moduleSection, requestResponse?.Module?.RequestModuleApi?.LogState);

					if (moduleModel == null)
					{
						moduleModel = await GetModuleAsync(moduleSection);
						if (moduleModel != null)
							moduleModel = await FindModuleApi(moduleModel, soapAction, absolutePath, moduleSection);
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetModuleLock.Release();
				}

				_ = moduleModel ?? throw ServiceBusClientException.ModuleNotFound(moduleSection);
			}

			if (moduleModel?.RequestModuleApi == null)
			{
				HandleCustomException(moduleSection, context, requestResponse.RequestUri);
				throw ServiceBusClientException.ModuleApiNotFound(absolutePath.TrimStart('/'));
			}

			if (moduleModel?.RequestModuleApi?.ModuleApiSteps != null &&
				moduleModel.RequestModuleApi.ExecuteMode == 1 &&
				!moduleModel.RequestModuleApi.ModuleApiSteps.Any(a => a.IsActive))
				throw ServiceBusClientException.ErrorInSettings("All Steps are Deactive");

			if (!moduleModel.IsActive || !moduleModel.RequestModuleApi.IsActive)
				throw ServiceBusClientException.ActiveModuleOrModuleApiNotFound(moduleSection);

			if (moduleModel.RequestModuleApi.MethodType != requestResponse.HttpMethod)
				throw ServiceBusClientException.HttpMethodInModuleApiAndRequestNotMatch(moduleModel.RequestModuleApi.MethodType.ToString(), requestResponse.HttpMethod.ToString());

			await CheckValidateRequestByInputType(requestResponse, moduleModel.RequestModuleApi);

			_logOptions.NoLogItems = moduleModel.RequestModuleApi.NoLogItems?.Split(';').ToList();

			return moduleModel;

		}

		private async Task CheckValidateRequestByInputType(RequestResponseModel requestResponse, ModuleApiModel model)
		{
			if (model.ValidateRequestByInputType)
			{

				if (model != null && model.ApiInputType != null)
				{
					Type apiInputType = await GetApiInputType(model.Id, model.ApiInputType.UpdatedAtTicks);

					if (apiInputType == null)
					{
						try
						{
							await GetApiInputTypeLock.WaitAsync();
							apiInputType = await GetApiInputType(model.Id, model.ApiInputType.UpdatedAtTicks);

							if (apiInputType == null)
							{
								var dll = Assembly.Load(model.ApiInputType.Dll);
								var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name.Equals("IRequestBody", StringComparison.OrdinalIgnoreCase)));
								if (type != null)
								{
									await SetApiInputType(model.Id, model.ApiInputType.UpdatedAtTicks, type);
									apiInputType = type;
								}
							}
						}
						finally
						{
							GetApiInputTypeLock.Release();
						}

					}

					try
					{
						if (apiInputType != null)
							requestResponse.RequestBodyBytes.ConvertToString().JsonDeserialize(apiInputType);
					}
					catch (Exception ex)
					{
						_logger.LogError(ex, "CheckValidateRequestByInputType failed");
						throw;
					}

				}
			}
		}

		private async Task<Type> GetApiInputType(int apiId, long updatedAtTicks)
		{
			Type inputType = null;
			if (SystemSettings.RequestManagerOptions.UseConcurrentDictionaryForApiInputType)
			{
				if (!_apiInputTypeDictionary.Items.TryGetValue(CacheKeys.ApiInputTypeKey(apiId, updatedAtTicks), out inputType))
					inputType = null;
			}
			else
			{
				inputType = _memCache.Get<Type>(CacheKeys.ApiInputTypeKey(apiId, updatedAtTicks));
			}

			return inputType;
		}

		private async Task SetApiInputType(int apiId, long updatedAtTicks, Type type)
		{
			if (SystemSettings.RequestManagerOptions.UseConcurrentDictionaryForApiInputType)
			{
				//Delete OldValues
				//var oldValues = _apiInputTypeDictionary.Items.Keys.Where(x => x.Contains(CacheKeys.ApiInputTypeKey(apiId, 0))).ToList();
				//foreach (var item in oldValues)
				//{
				//    _apiInputTypeDictionary.Items.Remove(item, out Type _type);
				//}
				_apiInputTypeDictionary.Items.TryAdd(CacheKeys.ApiInputTypeKey(apiId, updatedAtTicks), type);
			}
			else
			{
				_memCache.Set(CacheKeys.ApiInputTypeKey(apiId, updatedAtTicks), type);
			}
		}

		private void HandleCustomException(string moduleSection, RequestContext context, Uri uri)
		{

			var moduleAccPair = SystemSettings.RequestManagerOptions.MediatorOptions["ModuleSectionAcceptVersionPair"].SplitString(",");
			if (moduleAccPair == null || !moduleAccPair.Any())
				return;

			string excData = null;

			foreach (var item in moduleAccPair)
			{
				var pair = item.SplitString("@").ToList();
				if (string.Equals(pair.FirstOrDefault(), moduleSection, StringComparison.OrdinalIgnoreCase))
					excData = pair.LastOrDefault();
			}

			if (excData != null)
			{
				var data = excData.SplitString("#");
				if (!context.Request.Headers.ContainsKey("Accept-Version"))
					context.Request.Headers.Add("Accept-Version", new string[] { data.FirstOrDefault() });
				else
					context.Request.Headers["Accept-Version"] = new string[] { data.FirstOrDefault() };

				if (data.LastOrDefault() != null && data.Count() != 1)
				{
					var codeParamPair = data.LastOrDefault().SplitString("*");
					var slashCount = uri.AbsolutePath.Length - uri.AbsolutePath.Replace("/", "").Length - 1;

					var replacedStr = uri.AbsolutePath.Contains($"/{moduleSection}/", StringComparison.OrdinalIgnoreCase) ?
						uri.AbsolutePath.Replace($"/{moduleSection}/", string.Empty, StringComparison.OrdinalIgnoreCase) :
						uri.AbsolutePath.Replace($"/{moduleSection}", string.Empty, StringComparison.OrdinalIgnoreCase);

					if (slashCount > codeParamPair.Count())
						return;

					var errorList = new List<ErrorItem>();

					List<string> splittedStr = replacedStr.Split('/').ToList();
					var splittedStrCount = splittedStr.Count;
					var codeParamPairConut = codeParamPair.Count();

					if (slashCount < codeParamPairConut)
					{
						for (int i = 0; i < codeParamPairConut - splittedStrCount; i++)
							splittedStr.Add(string.Empty);
					}

					for (int i = 0; i < codeParamPairConut; i++)
					{
						if (string.IsNullOrWhiteSpace(splittedStr[i]))
						{
							var error = codeParamPair[i].SplitString(":");
							errorList.Add(new ErrorItem()
							{
								ParamName = error.FirstOrDefault(),
								Code = error.LastOrDefault().ToSafeInt()
							});
						}
					}

					if (errorList.Any())
						throw new MediatorException("InvalidPath", 1038, errorList);
				}
			}
		}

		public string FillSoapActionHeaderIfEmpty(RequestContext context, byte[] requestBodyBytes)
		{
			var action = "";
			_logger.LogDebug("Try to FillSoapActionHeaderIfEmpty");
			try
			{
				action = context.Request.Headers[Constants.Header.SoapAction];
				if (string.IsNullOrWhiteSpace(action) || action == "\"\"" && requestBodyBytes != null)
				{
					using (var stream = new MemoryStream(requestBodyBytes))
					{
						if (requestBodyBytes.Length > 0)
						{
							var element = XElement.Load(stream);

							if (element.Descendants().Any(n => n.Name.LocalName == "Header") && element.Descendants().Single(n => n.Name.LocalName == "Header").Elements()
									.Any(a => a.Name.LocalName == "Action"))
								action = element.Descendants().Single(n => n.Name.LocalName == "Header").Elements()
									.First(a => a.Name.LocalName == "Action").Value.Split('/').Last();

							if (string.IsNullOrWhiteSpace(action) || action == "\"\"")
								action = element.Descendants().Single(n => n.Name.LocalName == "Body").Elements().First().Name.LocalName;
						}
						else
							_logger.LogWarning("FillSoapActionHeaderIfEmpty failed requestBody Empty.");
					}
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "FillSoapActionHeaderIfEmpty failed.");
			}

			_logger.LogDebug($"FillSoapActionHeaderIfEmpty finished. SoapAction: {(string.IsNullOrEmpty(action) ? "is null" : action)}.");
			return action;
		}

		protected virtual async Task<ModuleModel> GetModuleAsync(string moduleSection)
		{
			ModuleModel moduleModel = null;
			try
			{
				_logger?.GetModuleFromDB(moduleSection);
				var query = _context.Modules
					.Include(i => i.ModuleEndPoints)
					.Include(i => i.Headers)
					.Include(i => i.StaticValues)
					.Include("ModuleApis.SoapModuleApiReplaceItems")
					.Include("ModuleApis.ModuleApiSteps.RequestEndPoint")
					.Include("ModuleApis.ModuleApiSteps.Mediator.MediatorRegexs.RegexRoll")
					.Include("ModuleApis.ModuleApiRegexes.RegexRoll")
					.Include("ModuleApis.ModuleCacheApiItems")
					.Include("ModuleApis.StaticValues")
					.Include("ModuleApis.ModuleApiAppSettings.AppSetting")
					.Include("ModuleApis.BusinessRuleMaps.BusinessRule.BusinessRuleOutputTypes")
					.Include("ModuleApis.BusinessRuleMaps.BusinessRule.BusinessRuleItems.BusinessRuleTemplatePropOperator.BusinessRuleTemplatePropType")
					.Include("ModuleApis.BusinessRuleMaps.BusinessRule.BusinessRuleItems.BusinessRuleTemplateProp.BusinessRuleTemplatePropType")
					.Include("ModuleApis.BusinessRuleMaps.BusinessRule.BusinessRuleTemplate.BusinessRuleTemplateMediators.Mediator.RequestEndPoint")
					.Include("ModuleApis.BusinessRuleMaps.BusinessRule.BusinessRuleTemplate.BusinessRuleTemplateMediators.Mediator.MediatorRegexs")
					.Include("ModuleApis.BusinessRuleMaps.BusinessRule.BusinessRuleTemplate.BusinessRuleTemplateMediators.Mediator.MediatorRegexs.RegexRoll")
					.Include("ModuleApis.ModuleApiProps")
					.Include("ModuleApis.ModuleApiSteps.ModuleApiStepDataMapping")
					.Include("ModuleApis.ModuleApiSteps.ModuleApiStepDecisions")
					.Include("ModuleApis.ModuleApiSteps.ModuleApiStepPropMappings")
					.Include("ModuleApis.Headers")
					.Include("ModuleApis.ModuleApiSteps.Headers")
					.Include("ModuleApis.ModuleApiInputOutputTypes")
					.Include("ModuleApis.ModuleApiInputOutputTypes.Bank")
					.Include("ModuleApis.ModuleApiSteps.Mediator")
					.Include("ModuleApis.ModuleApiSteps.ModuleApiStepClients")
					.Where(m => m.ModuleSection.ToLower() == moduleSection);

				if (SystemSettings.RequestManagerOptions.UseSplitQuery)
					query = query.AsSplitQuery();
				// var strQuery = query.Where(m => m.ModuleSection == moduleSection && m.IsActive).AsQueryable().ToQueryString();
				var contextModel = await query.Where(m => m.ModuleSection.ToLower() == moduleSection).AsNoTracking().FirstOrDefaultAsync();

				moduleModel = ModuleModel.Set(contextModel);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"GetModuleAsync {ex.Message}");
			}
			return moduleModel;

		}

		private async Task<ModuleModel> FindModuleApi(ModuleModel module, string soapAction, string absolutePath, string moduleSection)
		{
			_logger.LogWithState("Try to FindModuleApi", module?.RequestModuleApi?.LogState);
			try
			{
				var moduleApis = module?.ModuleApis?.ToList();

				if (moduleApis == null || !moduleApis.Any())
				{
					_logger.LogWithState($"Active moduleApi not found - ModuleName: {module.Name}", module?.RequestModuleApi?.LogState);
					return null;
				}

				ModuleApiModel moduleApiModel;
				List<ModuleApiModel> moduleApiModels = null;
				if (string.IsNullOrEmpty(soapAction))
				{
					var rgx = new Regex(moduleSection.Trim('/'), RegexOptions.IgnoreCase);
					var methodName = rgx.Replace(absolutePath.TrimStart('/'), "", 1);

					moduleApiModels = GetModuleApi(module, methodName);
					moduleApiModel = moduleApiModels?.FirstOrDefault();
				}
				else
				{
					moduleApiModel = moduleApis.SingleOrDefault(s => s.SoapAction != null &&
																	 s.SoapAction.Split(';')
																	 .Any(a => a.Trim('/').ToLower().Split('/').Last() == soapAction.ToLower().Replace("\"", "")));
					if (moduleApiModel != null)
						moduleApiModel.RequestSoapAction = soapAction;
				}
				module.ModuleApis.Clear();
				module.RequestModuleApi = moduleApiModel;

				if (moduleApiModels != null && moduleApiModels.Any())
					foreach (var item in moduleApiModels)
					{
						var path = absolutePath;
						if (item.ApiUrl.Contains("{"))
							path = moduleSection + "/" + Regex.Replace(item.ApiUrl, "{.*?}", "([^/]*)").Trim('/');

						await _cacheService.AddOrUpdateModulePerApiAsync(path, soapAction, module);
					}
				else if (module.RequestModuleApi != null)
					await _cacheService.AddOrUpdateModulePerApiAsync(absolutePath, soapAction, module);


				if (moduleApiModel == null)
					_logger.LogWithState($"Not match any moduleApi in module: {module.Name}, absolutePath: {absolutePath}", module?.RequestModuleApi?.LogState);
				else if (string.IsNullOrWhiteSpace(moduleApiModel.MediatorNamespace) && (module.ModuleEndPoints == null || !module.ModuleEndPoints.Any() || module.ModuleEndPoints.All(a => string.IsNullOrWhiteSpace(a.Url) || !a.Url.ToLower().Contains("http"))))
					throw ServiceBusServerException.NotFoundModuleEndpoint(module.Id);

				_logger.LogWithState($"FindModuleApi finished. soapAction: {soapAction}, moduleApiName: {moduleApiModel?.Name}.", module?.RequestModuleApi?.LogState);

				return module;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
				return null;
			}
		}

		private List<ModuleApiModel> GetModuleApi(ModuleModel module, string methodName)
		{
			_logger.LogWithState($"GetModuleApi by MethodName:{methodName}", module?.RequestModuleApi?.LogState);
			try
			{
				methodName = methodName.Trim('/');
				if (module.ModuleType != ModuleType.Soap)
				{
					string absolutePath;
					var sb = new StringBuilder();
					var moduleEndPointList = module.ModuleEndPoints.Where(w => !string.IsNullOrWhiteSpace(w.Url) && w.Url.ToLower().Contains("http")).ToList();

					if (!moduleEndPointList.Any())
						throw ServiceBusServerException.NotFoundModuleEndpoint(module.Id);


					List<ModuleApiModel> matches = new List<ModuleApiModel>();
					List<ModuleApiModel> extraMatches = new List<ModuleApiModel>();
					foreach (var moduleEndPointModel in moduleEndPointList)
					{
						absolutePath = new Uri(moduleEndPointModel.Url).AbsolutePath.Trim('/');
						sb.Append(absolutePath);
						sb.Append("/");
						sb.Append(methodName);
						var apis = module.ModuleApis?.Where(item => Regex.IsMatch(sb.ToString().Trim('/'),
							@"^(" + Regex.Replace(item.ApiUrl.Trim('/'), @"{\w*}", "[^/]*") + ")$",
							RegexOptions.IgnoreCase))
							?.ToList();
						if (apis != null && apis.Any())
							matches.AddRange(apis);

						sb.Clear();

						var api = apis.FirstOrDefault();
						if (api != null)
						{
							apis = module.ModuleApis?
								.Where(a => a.ApiUrl.Trim('/').Count(b => b == '/') == api.ApiUrl.Trim('/').Count(b => b == '/') && a.ApiUrl.Contains('{'))
								?.ToList();
							if (apis != null && apis.Any())
								extraMatches.AddRange(apis);
						}
					}
					if (matches.Any())
					{
						matches = matches
					?.Distinct()
					?.Select(a => new
					{
						Count = a.ApiUrl.Where(b => b == '{').Count(),
						ModuleApi = a
					})
					.OrderBy(a => a.Count)
					?.Select(a => a.ModuleApi)
					.ToList();

						matches?.AddRange(extraMatches);
						return matches?.Distinct().ToList();
					}
				}

				var moduleApi = module.ModuleApis.FirstOrDefault(item => Regex.IsMatch(methodName,
					$@"^({Regex.Replace(item.ApiUrl.Trim('/'), @"{\w*}", "[^/]*")})$", RegexOptions.IgnoreCase));

				return moduleApi != null ? new List<ModuleApiModel> { moduleApi } : null;

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}
			return null;
		}

		public async Task AddIpAddressForClient(ClientModel client, ModuleModel module, string ip)
		{
			try
			{
				_context.ClientIps.Add(new ClientIp { ClientId = client.Id, IpAddress = ip });
				await _context.SaveChangesAsync();
				await _cacheService.RemoveClientAsync(client.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Can not add Ip access to client with id: {client.Id} - requestedIp {ip}");
				throw;
			}
		}
		#endregion

		#region AuthMiddlware

		public async Task<bool> CheckClientInfoServiceAccess(RequestResponseModel requestResponse, string gateType)
		{
			var moduleApiModel = requestResponse.Module.RequestModuleApi;

			if (moduleApiModel == null)
			{
				_logger.LogWarning("ModuleApi is empty.");
				return false;
			}

			if (string.IsNullOrEmpty(gateType))
			{
				_logger.LogWarning("gateType is empty.");
				return false;
			}

			var accesssString = await _cacheService.GetClientInfoAccessAsync(requestResponse.Client.BasicAuthUsername, requestResponse.RequestSenderIp, gateType, requestResponse?.Module?.RequestModuleApi?.LogState);

			if (string.IsNullOrWhiteSpace(accesssString))
			{
				_logger.LogWithState("Try to find clientInfo access from db.", requestResponse?.Module?.RequestModuleApi?.LogState);
				var clientAccess = await _context.ClientInfoAccess.Where(a =>
					a.Ip == requestResponse.RequestSenderIp && a.GateType == gateType &&
					a.UserName == requestResponse.Client.BasicAuthUsername)
					.AsNoTracking()
					.FirstOrDefaultAsync();

				if (clientAccess == null)
				{
					_logger.LogWarning("Client access not found.");
					_logger.LogWarning($"INSERT INTO [dbo].[ClientInfoAccesses] ([UserName] ,[Ip] ,[GateType] ,[Access]) VALUES ('{requestResponse.Client.BasicAuthUsername}','{requestResponse.RequestSenderIp}','{gateType}', [accesssString])");

					return false;
				}

				accesssString = clientAccess.Access;
				await _cacheService.AddOrUpdateClientInfoAccess(requestResponse.Client.BasicAuthUsername, requestResponse.RequestSenderIp, gateType, accesssString);
			}

			var clientInfoServiceId = await _cacheService.GetClientInfoServiceIdAsync(moduleApiModel.Id.ToString());
			if (string.IsNullOrWhiteSpace(clientInfoServiceId))
			{
				_logger.LogWithState("Try to find clientInfo serviceId from db.", requestResponse?.Module?.RequestModuleApi?.LogState);
				var seviceMapping = await _context.ClientInfoServiceMapping.Where(a =>
					   a.EsbApiId == moduleApiModel.Id.ToString())
					.AsNoTracking()
					.FirstOrDefaultAsync();

				if (seviceMapping == null)
				{
					_logger.LogWarning("ServiceMapping not found.");
					_logger.LogWarning($"INSERT INTO [dbo].[ClientInfoServiceMappings] ([EsbApiId] ,[ClientInfoServiceId]) VALUES ('{moduleApiModel.Id}' ,'SepahClientInfoServiceId') --[SoapAction: {moduleApiModel.SoapAction}, moduleSection: {requestResponse.Module.ModuleSection}] ");
					return false;
				}

				clientInfoServiceId = seviceMapping.ClientInfoServiceId;
				await _cacheService.AddOrUpdateClientInfoServiceIdAsync(moduleApiModel.Id.ToString(), clientInfoServiceId);
			}

			if (accesssString[clientInfoServiceId.Substring(clientInfoServiceId.Length - 4, 4).ToSafeInt()] == '1')
				return true;

			_logger.LogWarning("ClientInfo user access denied.");

			return false;
		}

		public async Task<ClientModel> GetCIFClientByNicknameAndPasswordAsync(string nickname, string password)
		{
			_logger.LogDebug($"Try to GetCIFClientByNicknameAndPasswordAsync. nickname: {nickname}");
			var clientModel = await _cacheService.GetCIFClientAsync(nickname);
			if (clientModel == null)
			{
				try
				{
					await GetCifClientLock.WaitAsync();
					clientModel = await _cacheService.GetCIFClientAsync(nickname);
					if (clientModel == null)
					{
						_logger?.GetCIFClientFromDBWithNickname(nickname);
						var client = await _context
							.Clients
							.Include(x => x.ClientIps)
							.Include(i => i.ClientAccounts)
							.Include(i => i.Customer)
							.Where(c => c.CIFAuthNickname == nickname)
							.AsNoTracking()
							.FirstOrDefaultAsync();

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							await _cacheService.AddOrUpdateCIFClientAsync(clientModel, nickname);
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetCifClientLock.Release();
				}
			}

			if (!ActiveClientFound(clientModel))
			{
				object[] dataArray = { "description", @"عدم وجود سابقه مشتری در درگاه موردنظر", "errorCode", "UNKNOWN_ERROR" };
				throw SepahGateException.SepahCIFClientNotFound("عدم وجود سابقه مشتری در درگاه موردنظر", "SepahCIFClientNotFound", dataArray);
			}

			if (SystemSettings.RequestManagerOptions.EnableSHA1OnPassword)
				password = Cryptography.ToSHA1(password);

			if (clientModel.CIFPassword == null || !clientModel.CIFPassword.Equals(password, StringComparison.InvariantCultureIgnoreCase))
			{
				object[] dataArray = { "description", @"رمز اشتباه", "errorCode", "UNKNOWN_ERROR" };
				throw SepahGateException.SepahCIFClientWrongPassword("رمز اشتباه", "SepahCIFClientWringPassword", dataArray);
			}
			clientModel.CryptographyRequestPrivateKey = _clientKeyStore.GetClientPrivatKey(clientModel.ApiKey);

			_logger?.ClientModelWithNickname(nickname, clientModel);
			return clientModel;
		}

		public async Task<(bool IsSuccess, int rsCode)> UpdateClientPassword(int clientId, string sessionId, string oldPassword, string newPassword)
		{
			_logger.LogDebug($"UpdateClientPassword clientId:{clientId}");

			if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
				return (false, 1038);

			var res = (false, 0);
			try
			{
				var client = await _context.Clients.Include(a => a.Customer).FirstOrDefaultAsync(a => a.Id == clientId);

				if (client == null)
					return (false, 1019);

				if (SystemSettings.RequestManagerOptions.EnableSHA1OnPassword)
				{
					newPassword = Cryptography.ToSHA1(newPassword);
					oldPassword = Cryptography.ToSHA1(oldPassword);
				}

				if (oldPassword != client.CIFAuthPassword)
				{
					_logger.LogInformation(oldPassword + " *** " + client.CIFAuthPassword);
					return (false, 1017);
				}

				client.CIFAuthPassword = newPassword;

				if (await _context.SaveChangesAsync() > 0)
				{
					await _cacheService.RemoveCIFSessionId(sessionId);
					var clientModel = _mapper.Map<ClientModel>(client);
					await _cacheService.AddOrUpdateCIFClientAsync(clientModel, client.CIFAuthNickname);
					res = (true, 1);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}

			_logger.LogDebug($"Finish UpdateClientPassword clientId");

			return res;
		}

		public async Task<ClientModel> GetBasicAuthClient(BasicAuthClientInfo clientInfo)
		{
			_logger.LogDebug($"Try to GetBasicAuthClient. gateIndex: {clientInfo.gateIndex}, gateType: {clientInfo.gateType}, sequence:{clientInfo.sequence}, userName: {clientInfo.userCredentials.userName}");

			if (SystemSettings.RequestManagerOptions.EnableSHA1OnPassword)
				clientInfo.userCredentials.userPassword = Cryptography.ToSHA1(clientInfo.userCredentials.userPassword);

			var clientModel = await GetBasicAuthClientFromCache(clientInfo);

			if (clientModel == null)
			{
				try
				{
					await GetBasicAuthClientWithPassLock.WaitAsync();
					clientModel = await GetBasicAuthClientFromCache(clientInfo);
					if (clientModel == null)
					{
						_logger.LogDebug("Try GetBasicAuthClient from db.");

						var client = await _context
							.Clients
							.Include(x => x.ClientIps)
							.Include(i => i.ClientAccounts)
							.Include(i => i.Customer)
							.Where(c => c.BasicAuthUsername == clientInfo.userCredentials.userName
							&& c.BasicAuthPassword == clientInfo.userCredentials.userPassword)
							//&& c.BasicAuthGateType.ToLower() == clientInfo.gateType.ToLower()
							.AsNoTracking()
							.FirstOrDefaultAsync();

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							await _cacheService.AddOrUpdateBaicAuthClientAsync(clientModel, clientModel.BasicAuthUsername);
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetBasicAuthClientWithPassLock.Release();
				}
			}

			if (ActiveClientFound(clientModel))
				clientModel.CryptographyRequestPrivateKey = _clientKeyStore.GetClientPrivatKey(clientModel.ApiKey);

			_logger?.ClientModelWithNickname(clientInfo.userCredentials.userName, clientModel);
			return clientModel;
		}

		private async Task<ClientModel> GetBasicAuthClientFromCache(BasicAuthClientInfo clientInfo)
		{
			ClientModel clientModel = null;

			var cachedClientModel = await _cacheService.GetBasicAuthClientAsync(clientInfo.userCredentials.userName);
			if (cachedClientModel != null && cachedClientModel.BasicAuthPassword.ToUpper() == clientInfo.userCredentials.userPassword.ToUpper()) //&& cachedClientModel.BasicAuthGateType == clientInfo.gateType
				clientModel = cachedClientModel;

			return clientModel;
		}

		private bool ActiveClientFound(ClientModel clientModel)
		{
			return clientModel?.Enabled == true && clientModel?.EnabledCustomer == true;
		}

		public async Task<ClientModel> GetBasicAuthClient(string username)
		{
			_logger.LogDebug($"Try to GetBasicAuthClient by username: {username}");

			var clientModel = await _cacheService.GetBasicAuthClientAsync(username);
			if (clientModel == null)
			{
				try
				{
					await GetBasicAuthClientLock.WaitAsync();
					clientModel = await _cacheService.GetBasicAuthClientAsync(username);
					if (clientModel == null)
					{
						_logger.LogDebug("GetBasicAuthClient from DB");
						var client = await _context
							.Clients
							.Include(x => x.ClientIps)
							.Include(i => i.ClientAccounts)
							.Include(i => i.Customer)
							.Where(c => c.BasicAuthUsername == username)
							.AsNoTracking()
							.FirstOrDefaultAsync();

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							await _cacheService.AddOrUpdateBaicAuthClientAsync(clientModel, clientModel?.BasicAuthUsername);
						}
						else
							_logger.LogWarning($"Client not found for {username}.");
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetBasicAuthClientLock.Release();
				}
			}
			_logger.LogDebug($"Finish GetBasicAuthClient");

			return clientModel;
		}

		public async Task<ClientModel> GetClientByApiKeyAsync(string apiKey)
		{
			var clientModel = await _cacheService.GetClientAsync(apiKey);

			if (clientModel == null)
			{
				try
				{
					await GetClientLock.WaitAsync();
					clientModel = await _cacheService.GetClientAsync(apiKey);
					if (clientModel == null)
					{
						_logger?.GetClientFromDB(apiKey);

						var client = await _context
							.Clients
							.Include(i => i.ClientAccounts)
							.Include(x => x.StaticValues)
							.Include(x => x.ClientIps)
							.Include(x => x.Customer)
							.Where(c => c.ApiKey == apiKey)
							.AsNoTracking()
							.FirstOrDefaultAsync();

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							await _cacheService.AddOrUpdateClientAsync(clientModel, apiKey, client.Id);
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetClientLock.Release();
				}
			}

			if (!ActiveClientFound(clientModel))
				throw ServiceBusClientException.NotFoundActiveClient(apiKey);

			clientModel.CryptographyRequestPrivateKey = _clientKeyStore.GetClientPrivatKey(apiKey);
			return clientModel;
		}

		public async Task<ClientModel> GetClientByIpAsync(string ipAddress)
		{
			var clientModel = await _cacheService.GetClientByIpAsync(ipAddress);

			if (clientModel == null)
			{
				try
				{
					await GetClientByIpLock.WaitAsync();
					clientModel = await _cacheService.GetClientByIpAsync(ipAddress);
					if (clientModel == null)
					{
						_logger?.GetClientFromDB(ipAddress);
						var client = await GetClientByIpFromDb(ipAddress);

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							await _cacheService.AddOrUpdateClientAsync(clientModel, clientModel.ApiKey, client.Id);
							await _cacheService.AddOrUpdateClientByIpAsync(clientModel, ipAddress);
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetClientByIpLock.Release();
				}
			}

			if (!ActiveClientFound(clientModel))
				throw ServiceBusClientException.NotFoundActiveClient(ipAddress);

			clientModel.CryptographyRequestPrivateKey = _clientKeyStore.GetClientPrivatKey(clientModel.ApiKey);

			_logger?.ClientModel(clientModel.ApiKey, clientModel);

			return clientModel;
		}

		protected virtual async Task<Client> GetClientByIpFromDb(string ipAddress)
		{
			return await _context
								.Clients
								.Include(i => i.ClientIps)
								.Include(i => i.ClientAccounts)
								.Include(i => i.Customer)
								.Where(w => w.ClientIps.Any(a => a.IpAddress == ipAddress))
								.AsNoTracking()
								.FirstOrDefaultAsync();
		}

		public async Task<ClientModel> GetClientByIdAsync(int clientId)
		{
			var clientModel = await _cacheService.GetClientByIdAsync(clientId);
			if (clientModel == null)
			{
				try
				{
					await GetClientByIDLock.WaitAsync();
					clientModel = await _cacheService.GetClientByIdAsync(clientId);
					if (clientModel == null)
					{
						_logger.LogDebug($"GetClientByIdAsync from DB clientId: {clientId}");

						var client = await _context
							.Clients
							.Include(i => i.ClientAccounts)
							.Include(i => i.ClientIps)
							.Include(i => i.Customer)
							.Where(c => c.Id == clientId)
							.AsNoTracking()
							.FirstOrDefaultAsync();

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							clientModel.Ips = client.ClientIps.Select(item => item.IpAddress).ToList();
							await _cacheService.AddOrUpdateClientAsync(clientModel, clientId);
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetClientByIDLock.Release();

				}

			}


			_logger.LogDebug($"Finish GetClientByIdAsync.");
			return clientModel;
		}

		public async Task AddCIFSessionId(string sessionId, ClientModel client)
		{
			await _cacheService.AddCIFSessionIdAndApiKey(sessionId, client);
		}

		public async Task RemoveCIFSessionId(string sessionId)
		{
			await _cacheService.RemoveCIFSessionId(sessionId);
		}

		public async Task<ClientModel> GetCIFSession(string sessionId)
		{
			var clientModel = await _cacheService.GetCifSessionAsync(sessionId);
			return clientModel;
		}

		public async Task<ClientModel> GetClientBySsoIdAsync(string SsoClientId)
		{
			var clientModel = await _cacheService.GetClientBySsoClientId(SsoClientId);

			if (clientModel == null)
			{
				try
				{
					await GetClientBySsoLock.WaitAsync();
					clientModel = await _cacheService.GetClientBySsoClientId(SsoClientId);
					if (clientModel == null)
					{
						_logger?.GetClientFromDB(SsoClientId);

						var client = await _context
							.Clients
							.Include(x => x.ClientIps)
							.Include(i => i.ClientAccounts)
							.Include(i => i.Customer)
							.Where(c => c.SSOClientId == SsoClientId)
							.AsNoTracking()
							.FirstOrDefaultAsync();

						if (client != null)
						{
							clientModel = _mapper.Map<ClientModel>(client);
							await _cacheService.AddOrUpdateClientBySsoId(clientModel, client.SSOClientId);
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetClientBySsoLock.Release();
				}
			}

			if (!ActiveClientFound(clientModel))
				throw ServiceBusClientException.NotFoundActiveClient(SsoClientId);

			clientModel.CryptographyRequestPrivateKey = _clientKeyStore.GetClientPrivatKey(clientModel.ApiKey);
			_logger?.ClientModel(clientModel.ApiKey, clientModel);
			_logger?.ClientModel(clientModel.ApiKey, clientModel);

			return clientModel;
		}

		public async Task<bool> IsMatchClientAccountAndCifPasswordAsync(string accountNo, string password)
		{
			if (string.IsNullOrWhiteSpace(accountNo))
				throw new MediatorException("Wrong accountNo!", 1038);

			if (string.IsNullOrWhiteSpace(password))
				throw new MediatorException("Wrong password!", 1038);

			password = SystemSettings.RequestManagerOptions.EnableSHA1OnPassword ? Cryptography.ToSHA1(password) : password;
			var matchAccountAndPass = await _cacheService.IsMatchAccountNoAndCifStaticPassword(accountNo, password);

			if (!matchAccountAndPass)
			{
				_logger?.GetClientFromDB($"{accountNo}:{password}");

				var client = await _context
					.Clients
					.Include(i => i.ClientAccounts)
					.Where(c => c.CIFStaticPassword == password && c.ClientAccounts.Any(m => m.AccountNo == accountNo) && c.Enabled && c.Customer.Enabled)
					.AsNoTracking()
					.FirstOrDefaultAsync();

				if (client != null)
					await _cacheService.SetMatchAccountNoAndCifStaticPassword(accountNo, password, client.Id);
				else
					throw new MediatorException("Wrong match AccountNo and CIFStaticPassword!", 3159);
			}

			return true;
		}

		public async Task<bool> ChangeClientCifPassword(ClientModel client, string cifNicknamee, string oldPassword, string newPassword)
		{
			if (string.IsNullOrWhiteSpace(cifNicknamee))
				throw new MediatorException(nameof(cifNicknamee), 1038);

			if (string.IsNullOrWhiteSpace(oldPassword))
				throw new MediatorException(nameof(oldPassword), 1038);

			if (string.IsNullOrWhiteSpace(newPassword))
				throw new MediatorException(nameof(newPassword), 1038);

			oldPassword = SystemSettings.RequestManagerOptions.EnableSHA1OnPassword ? Cryptography.ToSHA1(oldPassword) : oldPassword;
			newPassword = SystemSettings.RequestManagerOptions.EnableSHA1OnPassword ? Cryptography.ToSHA1(newPassword) : newPassword;

			if (oldPassword == newPassword)
				throw new MediatorException("Wrong oldPassword equal newPassword", 3986);

			if (client.CIFStaticPassword != oldPassword)
				throw new MediatorException("Wrong oldPassword Entered", 1015);

			if (client.CIFNickname != cifNicknamee)
				throw new MediatorException("Wrong CIFNickname Entered", 1015);


			var clientForUpdate = await _context.Clients.FindAsync(client.Id);
			clientForUpdate.CIFStaticPassword = newPassword;
			await _context.SaveChangesAsync();

			await _cacheService.RemoveAllClient(client);
			foreach (var item in client.AccountNumbers)
				await _cacheService.RemoveKey(CacheKeys.AccountNoAndCIFStaticPass(oldPassword, item.AccountNo));

			return true;
		}

		#endregion

		#region AuthorizeMiddlware

		public async Task<SubscriptionModel> SetClientServiceAccessByOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
		{
			SubscriptionModel subscription = null;
			try
			{
				await GetSubscriptionLock.WaitAsync();

				subscription = await _cacheService.GetSubscriptionPerApiAsync(requestResponseModel.Module.Id, requestResponseModel.Module.RequestModuleApi.Id, requestResponseModel.Client.Id);

				if (subscription == null || subscription.RequestSubscriptionApi == null)
					subscription = await SetSubscription(requestResponseModel.Module, requestResponseModel.Client, tokenScopes);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}
			finally
			{
				GetSubscriptionLock.Release();
			}

			if (subscription == null || !subscription.IsActive || subscription.RequestSubscriptionApi == null || !subscription.RequestSubscriptionApi.IsActive)
				throw ServiceBusClientException.NoSubscription(requestResponseModel.Client.Id, requestResponseModel.RequestUri.AbsolutePath);

			if (requestResponseModel.Module.ModuleType != ModuleType.Soap)
				CreateEndpointUri(subscription.RequestSubscriptionApi, requestResponseModel.RequestUri);

			return subscription;
		}

		public async Task<SubscriptionModel> GetClientServiceAccess(RequestResponseModel requestResponseModel)
		{

			var subscription = await _cacheService.GetSubscriptionPerApiAsync(requestResponseModel.Module.Id, requestResponseModel.Module.RequestModuleApi.Id, requestResponseModel.Client.Id);

			if (subscription == null)
			{
				try
				{
					await GetSubscriptionLock.WaitAsync();

					subscription = await _cacheService.GetSubscriptionPerApiAsync(requestResponseModel.Module.Id, requestResponseModel.Module.RequestModuleApi.Id, requestResponseModel.Client.Id);

					if (subscription == null)
						subscription = await GetSubscriptionAsync(requestResponseModel.Module, requestResponseModel.Module.RequestModuleApi, requestResponseModel.Client.Id);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetSubscriptionLock.Release();
				}
			}

			if (subscription == null || !(subscription.IsActive == true && subscription.RequestSubscriptionApi.IsActive == true))
			{
				if (SystemSettings.RequestManagerOptions.GrantAccessAutomatically)
				{
					try
					{
						await AddOrCompleteAccess(requestResponseModel.Module, requestResponseModel.Client, requestResponseModel.Module.RequestModuleApi.Id);
						await _cacheService.RemoveSubscriptionPerApiAsync(requestResponseModel.Module.Id, requestResponseModel.Module.RequestModuleApi.Id, requestResponseModel.Client.Id);
					}
					catch (Exception ex)
					{
						_logger.LogError(ex, ex.Message);
						throw;
					}
				}

				throw ServiceBusClientException.NoSubscription(requestResponseModel.Client.Id, requestResponseModel.RequestUri.AbsolutePath);
			}

			if (requestResponseModel.Module.ModuleType != ModuleType.Soap)
				CreateEndpointUri(subscription.RequestSubscriptionApi, requestResponseModel.RequestUri);

			return subscription;
		}

		public async Task<SubscriptionModel> GetClientServiceAccessOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
		{
			var scopeModuleApi = await ExtractScopeModuleApi(requestResponseModel, tokenScopes);

			if (scopeModuleApi == null)
			{
				try
				{
					await GetScopeModuleApiLock.WaitAsync();
					scopeModuleApi = await ExtractScopeModuleApi(requestResponseModel, tokenScopes);

					if (scopeModuleApi == null)
					{
						var moduleApiScopeInDb = await _context.ScopeModuleApis.Include(x => x.Scope)
						.FirstOrDefaultAsync(a => tokenScopes.Any(ts => a.Scope.Name == ts) &&
												  a.ModuleApi.Id == requestResponseModel.Module.RequestModuleApi.Id);

						if (moduleApiScopeInDb == null)
							throw ServiceBusClientException.NoSubscription(requestResponseModel.Client.Id, requestResponseModel.RequestUri.AbsolutePath);

						await _cacheService.AddOrUpdateScopeModuleApiSubscriptionAsync(new ScopeModuleApiModel
						{
							ModuleApiId = moduleApiScopeInDb.ModuleApiId,
							ScopeId = moduleApiScopeInDb.ScopeId,
							ScopeName = moduleApiScopeInDb?.Scope?.Name
						});
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
					throw;
				}
				finally
				{
					GetScopeModuleApiLock.Release();

				}
			}


			var subscription = await _cacheService.GetSubscriptionPerApiAsync(requestResponseModel.Module.Id, requestResponseModel.Module.RequestModuleApi.Id, requestResponseModel.Client.Id);
			if (subscription == null)
			{
				try
				{
					await GetSubscriptionLock.WaitAsync();

					subscription = await _cacheService.GetSubscriptionPerApiAsync(requestResponseModel.Module.Id, requestResponseModel.Module.RequestModuleApi.Id, requestResponseModel.Client.Id);

					if (subscription == null)
						subscription = await GetSubscriptionAsync(requestResponseModel.Module, requestResponseModel.Module.RequestModuleApi, requestResponseModel.Client.Id);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					GetSubscriptionLock.Release();
				}
			}

			if (subscription == null)
				return null;

			if (requestResponseModel.Module.ModuleType != ModuleType.Soap)
				CreateEndpointUri(subscription.RequestSubscriptionApi, requestResponseModel.RequestUri);

			return subscription;
		}

		private async Task<ScopeModuleApiModel> ExtractScopeModuleApi(RequestResponseModel requestResponseModel, List<string> tokenScopes)
		{
			ScopeModuleApiModel scopeModuleApi = null;

			foreach (var scope in tokenScopes)
			{
				scopeModuleApi = await _cacheService.GetScopeModuleApiAsync(scope, requestResponseModel.Module.RequestModuleApi.Id);
				if (scopeModuleApi != null)
					break;
			}

			return scopeModuleApi;
		}


		#endregion

		#region RedirectMiddlware

		public (string moduleSection, string pathAndQuery) GetPathAndQuery(Uri uri)
		{
			bool isAsync = false;
			string pathAndQuery = string.Empty;
			string moduleSection = string.Empty;
			if (uri.Segments.Length > 1)
			{
				if (uri.Segments[1].Trim('/').ToLower() == "async")
				{
					isAsync = true;
				}

				if (!isAsync)
				{
					moduleSection = uri.Segments[1].Trim('/');
					pathAndQuery = uri.PathAndQuery;
				}
				else if (uri.Segments.Length > 2)
				{
					moduleSection = uri.Segments[2].Trim('/');
					Regex rgx = new Regex("/" + uri.Segments[1], RegexOptions.IgnoreCase);
					pathAndQuery = rgx.Replace(uri.PathAndQuery, "/", 1);
				}
			}

			return (moduleSection, pathAndQuery);
		}

		private void CreateEndpointUri(SubscriptionApiModel subscriptionApiModel, Uri uri)
		{
			var queryString = GetPathAndQuery(uri);
			var rgx = new Regex(queryString.moduleSection.Trim('/'), RegexOptions.IgnoreCase);
			var path = rgx.Replace(queryString.pathAndQuery, "", 1).Trim('/');
			foreach (var endPoint in subscriptionApiModel.EndPoints)
				endPoint.MethodName = path;
		}

		private async Task<SubscriptionModel> GetSubscriptionAsync(ModuleModel moduleModel, ModuleApiModel moduleApi, int clientId)
		{
			SubscriptionModel subscriptionModel = null;
			try
			{
				_logger?.GetSubscriptionFromDB(moduleModel.Id, clientId);
				var subscriptionDb = await _context.Subscriptions
					.Include(i => i.SubscriptionIpLimitations)
					.Include(i => i.SubscriptionEndpoints)
					.Include(i => i.SubscriptionApis)
					.Include(i => i.StaticValues)
					.Include("SubscriptionApis.ModuleApi")
					.Include("SubscriptionApis.SubscriptionApiRules")
					.Include("SubscriptionApis.BusinessRuleMaps.BusinessRule.BusinessRuleOutputTypes")
					.Include("SubscriptionApis.BusinessRuleMaps.BusinessRule.BusinessRuleItems.BusinessRuleTemplatePropOperator.BusinessRuleTemplatePropType")
					.Include("SubscriptionApis.BusinessRuleMaps.BusinessRule.BusinessRuleItems.BusinessRuleTemplateProp.BusinessRuleTemplatePropType")
					.Include("SubscriptionApis.BusinessRuleMaps.BusinessRule.BusinessRuleTemplate.BusinessRuleTemplateMediators.Mediator.RequestEndPoint")
					.Include("SubscriptionApis.BusinessRuleMaps.BusinessRule.BusinessRuleTemplate.BusinessRuleTemplateMediators.Mediator.MediatorRegexs")
					.Where(s => s.ModuleId == moduleModel.Id && s.ClientId == clientId)
					.AsNoTracking()
					.FirstOrDefaultAsync();

				subscriptionModel = SubscriptionModel.Set(subscriptionDb, moduleModel);

				var subscriptionApisModel = subscriptionModel?.SubscriptionApis.FirstOrDefault(w => w.ModuleApiId == moduleApi.Id);

				if (subscriptionApisModel == null)
					return null;

				subscriptionModel.SubscriptionApis.Clear();
				subscriptionModel.RequestSubscriptionApi = subscriptionApisModel;

				await _cacheService.AddOrUpdateSubscriptionPerApiAsync(subscriptionModel, moduleModel.Id, moduleApi.Id, clientId);

				_logger?.SubscriptionModel(moduleModel.Id, moduleApi.Id, clientId, subscriptionModel);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "GetSubscriptionAsync " + ex.Message);
			}
			return subscriptionModel;
		}

		private async Task<SubscriptionModel> SetSubscription(ModuleModel module, ClientModel client, List<string> tokenScopes)
		{
			try
			{
				var tokenScopeModuleApi = await _context.ScopeModuleApis
					.FirstOrDefaultAsync(sm => sm.ModuleApiId == module.RequestModuleApi.Id && tokenScopes.Any(ts => ts == sm.Scope.Name));

				if (tokenScopeModuleApi == null)
					throw ServiceBusClientException.ModuleApiNotMatch(client.Id, tokenScopes);

				await AddOrCompleteAccess(module, client, tokenScopeModuleApi.ModuleApiId);
				return await GetSubscriptionAsync(module, module.RequestModuleApi, client.Id);
			}
			catch (ServiceBusClientException ex)
			{
				_logger.LogError("SetOAuthSubscriptionFailed", ex);
				throw;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task AddOrCompleteAccess(ModuleModel module, ClientModel client, int apiId)
		{
			var dateTimeNow = DateTime.Now;
			var subscribtion = await _context.Subscriptions
				.Include(i => i.SubscriptionEndpoints)
				.Include(i => i.SubscriptionApis)
				.Include(i => i.SubscriptionIpLimitations)
				.Include("SubscriptionApis.SubscriptionApiRules")
				.Include(x => x.StaticValues)
				.Where(p => p.ClientId == client.Id && p.ModuleId == module.Id)
				.AsNoTracking()
				.FirstOrDefaultAsync();

			if (subscribtion == null)
			{
				subscribtion = AddSubscription(module, client, dateTimeNow);
			}
			else
			{
				if (!subscribtion.IsActive)
				{
					subscribtion.IsActive = true;
					_context.Entry(subscribtion).State = EntityState.Modified;
					await _context.SaveChangesAsync();
				}

				if (!subscribtion.SubscriptionEndpoints.Any() || !subscribtion.SubscriptionEndpoints.Any(x =>
						module.ModuleEndPoints.Any(t => t.Id == x.ModuleEndPointId)))
				{
					foreach (var item in module.ModuleEndPoints)
					{
						_context.SubscriptionEndpoints.Add(new SubscriptionEndpoint
						{
							Weight = 1,
							IsActive = true,
							ModuleEndPointId = item.Id,
							Order = 1,
							CreatedAt = dateTimeNow,
							UpdatedAt = dateTimeNow,
							CreatedBy = 7,
							UpdatedBy = 7,
							Version = 1,
							SubscriptionId = subscribtion.Id
						});
					}
				}

				if (!subscribtion.SubscriptionApis.Any())
				{
					_context.SubscriptionApis.Add(new SubscriptionApi
					{
						ModuleApiId = module.RequestModuleApi.Id,
						IsActive = true,
						IsResponseSignMandatory = false,
						IsRequestEncryptionMandatory = false,
						IsResponseEncryptionMandatory = false,
						CreatedAt = dateTimeNow,
						UpdatedAt = dateTimeNow,
						CreatedBy = 7,
						UpdatedBy = 7,
						Version = 1,
						SubscriptionId = subscribtion.Id,
						SubscriptionApiRules = new List<SubscriptionApiRule>
									{
										new SubscriptionApiRule()
										{
											PeriodType = RulePeriodType.Daily,
											CreatedAt = dateTimeNow,
											UpdatedAt = dateTimeNow,
											CreatedBy = 7,
											UpdatedBy = 7,
											Version = 1
										}
									}
					});
				}
				else if (subscribtion.SubscriptionApis.Any(x => apiId == x.ModuleApiId))
				{
					var moduleApiId = module.RequestModuleApi.Id;

					var InactiveApi = _context.SubscriptionApis
						.Include(i => i.SubscriptionApiRules)
						.Where(x => x.ModuleApiId == moduleApiId && x.SubscriptionId == subscribtion.Id)
						.FirstOrDefault();
					if (InactiveApi != null && InactiveApi.IsActive == false)
						InactiveApi.IsActive = true;
					if (!InactiveApi.SubscriptionApiRules.Any())
					{
						InactiveApi.SubscriptionApiRules = new List<SubscriptionApiRule>
								{
									new SubscriptionApiRule()
									{
										PeriodType = RulePeriodType.Daily,
										CreatedAt = dateTimeNow,
										UpdatedAt = dateTimeNow,
										CreatedBy = 7,
										UpdatedBy = 7,
										Version = 1
									}
								};
					}

				}
				else if (!subscribtion.SubscriptionApis.Any(x => apiId == x.ModuleApiId))
				{
					_context.SubscriptionApis.Add(new SubscriptionApi
					{
						ModuleApiId = module.RequestModuleApi.Id,
						IsActive = true,
						IsResponseSignMandatory = false,
						IsRequestEncryptionMandatory = false,
						IsResponseEncryptionMandatory = false,
						CreatedAt = dateTimeNow,
						UpdatedAt = dateTimeNow,
						CreatedBy = 7,
						UpdatedBy = 7,
						Version = 1,
						SubscriptionId = subscribtion.Id,
						SubscriptionApiRules = new List<SubscriptionApiRule>
								{
									new SubscriptionApiRule()
									{
										PeriodType = RulePeriodType.Daily,
										CreatedAt = dateTimeNow,
										UpdatedAt = dateTimeNow,
										CreatedBy = 7,
										UpdatedBy = 7,
										Version = 1
									}
								}
					});
				}

			}

			await _context.SaveChangesAsync();
		}

		private Subscription AddSubscription(ModuleModel module, ClientModel client, DateTime dateTimeNow)
		{
			Subscription subscribtion = new Subscription
			{
				ClientId = client.Id,
				ModuleId = module.Id,
				IsActive = true,
				CreatedAt = dateTimeNow,
				UpdatedAt = dateTimeNow,
				Version = 1,
				CreatedBy = 7,
				UpdatedBy = 7,
				SubscriptionEndpoints = new List<SubscriptionEndpoint>(),
				SubscriptionApis = new List<SubscriptionApi>(),
				SubscriptionIpLimitations = new List<SubscriptionIpLimitation>(),
				StaticValues = new List<StaticValue>()
			};
			subscribtion.SubscriptionApis.Add(new SubscriptionApi
			{
				ModuleApiId = module.RequestModuleApi.Id,
				IsActive = true,
				IsResponseSignMandatory = false,
				IsRequestEncryptionMandatory = false,
				IsResponseEncryptionMandatory = false,
				CreatedAt = dateTimeNow,
				UpdatedAt = dateTimeNow,
				CreatedBy = 7,
				UpdatedBy = 7,
				Version = 1,
				SubscriptionApiRules = new List<SubscriptionApiRule>
								{
									new SubscriptionApiRule
									{
										PeriodType = RulePeriodType.Daily,
										CreatedAt = dateTimeNow,
										UpdatedAt = dateTimeNow,
										CreatedBy = 7,
										UpdatedBy = 7,
										Version = 1,
									}
								}
			});


			foreach (var item in module.ModuleEndPoints)
			{
				subscribtion.SubscriptionEndpoints.Add(new SubscriptionEndpoint
				{
					Weight = 1,
					IsActive = true,
					ModuleEndPointId = item.Id,
					Order = 1,
					CreatedAt = dateTimeNow,
					UpdatedAt = dateTimeNow,
					CreatedBy = 7,
					UpdatedBy = 7,
					Version = 1
				});
			}

			_context.Subscriptions.Add(subscribtion);
			return subscribtion;
		}

		private bool CheckIpLimitation(SubscriptionModel subscription, string ip)
		{
			if (subscription.SubscriptionIpLimitations.Count == 0)
				return true;

			return subscription.SubscriptionIpLimitations.Any(ipLimitation => IsIpInRange(ipLimitation.FromIpAddress, ipLimitation.ToIpAddress, ip));
		}

		private Task<bool> CheckThrottleAsync(SubscriptionApiModel subscriptionApi)
		{
			return _subscriptionThrottleService.CheckLimitationsAsync(subscriptionApi);
		}

		private static bool IsIpInRange(string fromIpAddress, string toIpAddress, string clientIp)
		{
			long ipStart = BitConverter.ToInt32(IPAddress.Parse(fromIpAddress).GetAddressBytes().Reverse().ToArray(), 0);

			long ipEnd = BitConverter.ToInt32(IPAddress.Parse(toIpAddress).GetAddressBytes().Reverse().ToArray(), 0);

			long ip = BitConverter.ToInt32(IPAddress.Parse(clientIp).GetAddressBytes().Reverse().ToArray(), 0);

			return ip >= ipStart && ip <= ipEnd;
		}

		#endregion

		#region ESBMessage

		public async Task<Message> GetResultMessageByRsCode(int rsCode)
		{
			Message message;
			try
			{
				if (rsCode == 0)
				{
					message = new Message
					{
						EnMessage = "Your operation failed due to the a problem",
						FaMessage = "به علت بروز مشکل عملیات شما انجام نشد",
						RsCode = rsCode,
						Title = "UnknownError"
					};
					return await Task.FromResult(message);
				}

				if (rsCode == 1)
				{
					message = new Message
					{
						EnMessage = "The operation finished successfuly.",
						FaMessage = "عمليات با موفقيت انجام شد",
						RsCode = rsCode,
						Title = "SuccessResult"
					};
					return await Task.FromResult(message);
				}

				message = await _cacheService.GetResultMsgByRscodeAsync(rsCode);
				if (message == null)
				{
					_logger.LogDebug("GetResMsgByRsCode from DB. RsCode: " + rsCode);
					var resultMessage = _context.ResultMessages.AsNoTracking().AsEnumerable().Single(s => s.RsCode == rsCode);
					message = Message.Set(resultMessage);
					await _cacheService.AddOrUpdateResultMsgByRscodeAsync(rsCode, message);
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Message not found.", "rsCode", rsCode);
				message = new Message();
			}

			return message;
		}

		public async Task<Message> GetResultMessageByTitle(string title)
		{
			Message message;
			try
			{
				if (title == "UnknownError")
				{
					message = new Message
					{
						EnMessage = "Your operation failed due to the a problem",
						FaMessage = "به علت بروز مشکل عملیات شما انجام نشد",
						RsCode = 0,
						Title = "UnknownError"
					};
					return await Task.FromResult(message);
				}

				if (title == "SuccessResult")
				{
					message = new Message
					{
						EnMessage = "The operation finished successfuly.",
						FaMessage = "عمليات با موفقيت انجام شد",
						RsCode = 1,
						Title = "SuccessResult"
					};
					return await Task.FromResult(message);
				}

				message = await _cacheService.GetResultMsgByTitleAsync(title);
				if (message == null)
				{
					_logger.LogDebug("GetResultMessageByTitle from DB");
					var resultMessage = _context.ResultMessages.AsNoTracking().AsEnumerable().Single(s => s.Title.ToLower() == title.ToLower());
					message = Message.Set(resultMessage);
					await _cacheService.AddOrUpdateResultMsgByTitleAsync(title, message);
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Message not found.", "title", title);
				message = new Message();
			}

			return message;
		}

		public async Task<Message> GetThirdPartyResultMessagesOrSelectRsCode(string sourceName, string sourceRsCode, int selectRsCode = 4129, int rsCodeDef = 0)
		{
			var result = await GetThirdPartyResultMessages(sourceName, sourceRsCode);
			if (result.RsCode == rsCodeDef)
				result = await GetResultMessageByRsCode(selectRsCode);
			return result;
		}

		public async Task<Message> GetThirdPartyResultMessages(string sourceName, string sourceRsCode)
		{
			Message message;
			try
			{
				message = await _cacheService.GetThirdPartyMsgAsync(sourceName, sourceRsCode);
				if (message == null)
				{
					_logger.LogDebug("GetThirdPartyResultMessages from DB");
					var thirdPartyMsg = _context.ThirdPartyMsgMappings.Include(i => i.ResultMessage).AsNoTracking()
						.Single(w => w.SourceName.ToLower() == sourceName.ToLower() && w.SourceRsCode.ToLower() == sourceRsCode.ToLower());
					var thirdPartyMsgModel = ThirdPartyMsgMappingModel.Set(thirdPartyMsg);
					await _cacheService.AddOrUpdateThirdPartyMsgAsync(sourceName, sourceRsCode, thirdPartyMsgModel);
					message = thirdPartyMsgModel;
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Message not found.", "sourceName", sourceName, "sourceRsCode", sourceRsCode);
				message = new Message();
			}

			return message;
		}

		public async Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
		{
			var messageList = new List<ThirdPartyMsgMappingModel>();
			try
			{
				messageList = await _cacheService.GetThirdPartyMsgByEsbRsCode(sourceName, esbRsCode);
				if (messageList == null)
				{
					_logger.LogDebug("GetThirdPartyMsgByRsCode from DB");
					var thirdPartyMessageList = await _context.ThirdPartyMsgMappings.Include(i => i.ResultMessage).AsNoTracking()
						.Where(tpm => tpm.IPGRsCode == esbRsCode && tpm.SourceName.ToLower() == sourceName.ToLower())
						.Select(s => new ThirdPartyMsgMappingModel()
						{
							SourceName = s.SourceName,
							RsCode = s.IPGRsCode,
							SourceRsCode = s.SourceRsCode,
							Title = s.ResultMessage.Title,
							EnMessage = s.ResultMessage.EnMessage,
							FaMessage = s.ResultMessage.FaMessage
						})
						.ToListAsync();
					if (thirdPartyMessageList.Any())
						await _cacheService.AddOrUpdateThirdPartyMsgByEsbRsCodeAsync(sourceName, esbRsCode, thirdPartyMessageList);
					messageList = thirdPartyMessageList;
				}
				if (messageList.Count != 1)
					_logger.LogWarning(
						messageList.Any()
							? $"MultipleResultFromGetThirdPartyMsgByEsbRsCode.SourceName:{sourceName},EsbRsCode:{esbRsCode}"
							: $"NoResultFromGetThirdPartyMsgByEsbRsCode.SourceName:{sourceName},EsbRsCode:{esbRsCode}");
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, $"EsbMessage not Defined.SourceName:{sourceName},RsCode:{esbRsCode}");
				return messageList;
			}
			return messageList;
		}

		public Task<int> MapRSCodeCoreToEdgham(string coreRsCode)
		{
			if (string.IsNullOrWhiteSpace(coreRsCode) || !SepahDataStructures.CoreToEdghamRsCodeMappings.ContainsKey(coreRsCode))
				return Task.FromResult(0);

			return Task.FromResult(SepahDataStructures.CoreToEdghamRsCodeMappings[coreRsCode]);
		}

		public Task<int> MapRSCodeCMSToEdgham(ICmsBaseResponseObject item)
		{
			if (!SepahDataStructures.CMSToEdghamRsCodeMappings.ContainsKey(item.CmsRscodeKeyGenerator().Result))
				return Task.FromResult(0);

			return Task.FromResult(SepahDataStructures.CMSToEdghamRsCodeMappings[item.CmsRscodeKeyGenerator().Result]);
		}

		public Task<string> CoreStatementMappings(string code)
		{
			if (string.IsNullOrWhiteSpace(code) || !SepahDataStructures.CoreStatementMappings.ContainsKey(code))
				return Task.FromResult("");

			return Task.FromResult(SepahDataStructures.CoreStatementMappings[code]);
		}

		public Task<string> SepahAccountTypeMappings(string code)
		{
			if (string.IsNullOrWhiteSpace(code) || !SepahDataStructures.SepahAccountTypeMappings.ContainsKey(code))
				return Task.FromResult("0");

			return Task.FromResult(SepahDataStructures.SepahAccountTypeMappings[code]);
		}

		public Task<Message> GetMessageWithCmsResponse(string rsCode, string inputData)
		{
			var sourceRsCode = rsCode + "-" + inputData;
			return GetThirdPartyResultMessages("Cms", sourceRsCode);
		}

		#endregion

		#region Mediators

		public async Task<(string, string)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
		{
			//IBillSerialNumberAction handler = string.IsNullOrWhiteSpace(transferMoneyBillNumber) ? _esbBillSerialNumber : _coreBillSerialNumber;
			//BillSerialNumberAction handler = _esbBillSerialNumber;
			return await MakeBillSerialNumber(depositNumber, transferMoneyBillNumber, amount);
		}

		public Task<(string billSerialNUmber, string secondaryBillSerialNumber)> MakeBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
		{
			int GetStringCheckSum(string input)
			{
				return input.Sum(c => c - 48);
			}
			var randomUniqueValue = Guid.NewGuid().ToString().Replace("-", string.Empty);
			var uniqueValue = $"{SystemSettings.RequestManagerOptions.CompanyInitial}{randomUniqueValue}";
			var checkSumValue = GetStringCheckSum(SystemSettings.RequestManagerOptions.CompanyCode + uniqueValue);
			var billSerialNumber = $"{SystemSettings.RequestManagerOptions.CompanyCode}/{uniqueValue}/{checkSumValue}";
			return Task.FromResult((billSerialNumber, billSerialNumber));
		}

		public Task<Dictionary<string, string>> GetMediatorServiceOptions()
		{
			return Task.FromResult(SystemSettings.RequestManagerOptions.MediatorOptions);
		}

		public Task GetRequestManagerOptions()
		{
			return Task.FromResult(SystemSettings.RequestManagerOptions);
		}

		public Task<string> GetMediatorServiceOption(string key)
		{
			return !SystemSettings.RequestManagerOptions.MediatorOptions.ContainsKey(key) ?
				Task.FromResult(string.Empty) :
				Task.FromResult(SystemSettings.RequestManagerOptions.MediatorOptions[key]);
		}

		public IMapper GetMapper()
		{
			return _mapper;
		}

		public async Task<long> GetRefNumber()
		{
			long refNum;
			_logger.LogInformation("GetRefNumber");
			try
			{
				var refNumObj = _context.ReferenceNumbers.Add(new ReferenceNumber { InsertDate = DateTime.Now });
				await _context.SaveChangesAsync();
				refNum = (SystemSettings.RequestManagerOptions.RefNumberPrefix + refNumObj.Entity.Id.ToString()).ToSafeLong();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "GetRefNumber " + ex.Message);
				throw;
			}
			return refNum;
		}

		#endregion

		#region Harim

		public async Task<EncOtpRequestData> Encrypt(byte[] data, string publicKey)
		{

			var encryptedMessage = await _cryptographyService.EncryptData(data, publicKey);
			return new EncOtpRequestData
			{
				encryptedKey = ByteArrayToHexString(encryptedMessage.EncryptedAesKey),
				encryptedData = ByteArrayToHexString(encryptedMessage.EncryptedData),
				iv = ByteArrayToHexString(encryptedMessage.AesIv)
			};
			//return JsonConvert.SerializeObject(result);

		}

		public Task<byte[]> Decrypt(EncryptedMessage message, string rsaPrivateKey)
		{
			return _cryptographyService.DecryptData(message, rsaPrivateKey);
		}

		public static string ByteArrayToHexString(byte[] bytes)
		{
			var hexString = new StringBuilder(bytes.Length * 2);
			foreach (var item in bytes)
				hexString.Append(item.ToString("X2"));

			return hexString.ToString().ToUpper();
		}

		public void SetHarimSignature(DispatcherMessage dispatcherMessage, string privateKeyXml, string queryString = null, string[] exceptionHeaders = null)
		{
			var requestParameters = !string.IsNullOrWhiteSpace(queryString) ?
				queryString.Split('&')
					.Select(a => new
					{
						Key = HttpUtility.UrlEncode(a.Split('=')[0]),
						Value = HttpUtility.UrlEncode(a.Split('=').Length == 2 ? a.Split('=')[1] : "")
					})
					.OrderBy(a => a.Key)
					.Select(a => a.Key + "=" + a.Value)
					.Aggregate((a, b) => a + "&" + b) : "";

			var canonicalHeaders = "\n";

			IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = dispatcherMessage.RequestHeaders;
			if (exceptionHeaders != null && exceptionHeaders.Any())
				filteredHeaders = dispatcherMessage.RequestHeaders
					.Where(a => !exceptionHeaders.Contains(a.Key));

			if (filteredHeaders.Any())
				canonicalHeaders = filteredHeaders
										.Select(a => new { Key = a.Key.ToLower(), Value = a.Value.First().ToString().Trim().Replace(" ", "").Replace("  ", "").Replace("\t", "") })
										.OrderBy(a => a.Key)
										.Select(a => a.Key + ":" + a.Value)
										.Aggregate((a, b) => a + "\n" + b) + "\n";

			var signedHeaders = filteredHeaders.Select(a => a.Key.ToLower())
				.OrderBy(a => a)
				.Aggregate((a, b) => a + ";" + b);

			var canonicalRequestParams = new[] {
				dispatcherMessage.HttpMethod.ToString().ToUpper(),
				dispatcherMessage.EndPointModel.MethodName,
				requestParameters,
				canonicalHeaders,
				signedHeaders,
				dispatcherMessage.SecondaryBodyBytes.ConvertToString().ToSha256()
			};

			var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);
			_logger.LogWithState($"canonicalRequestString: {canonicalRequestString}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			var canonicalRequestHash = canonicalRequestString.ToSha256();

			_logger.LogWithState($"canonicalRequestHash: {canonicalRequestHash}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			var signedCanonicalReq = canonicalRequestHash.SignWithRsa(privateKeyXml);
			//var signedCanonicalReq2 = canonicalRequestHash.Verify(signedCanonicalReq, _options.MediatorOptions.First(a => a.Key == "HarimPublicKey").Value);
			_logger.LogWithState($"signedCanonicalReq: {signedCanonicalReq}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			if (!dispatcherMessage.RequestHeaders.ContainsKey("Signature"))
				dispatcherMessage.RequestHeaders.Add("Signature", new string[] { signedCanonicalReq });
			else
				dispatcherMessage.RequestHeaders["Signature"] = new string[] { signedCanonicalReq };

			if (!dispatcherMessage.RequestHeaders.ContainsKey("SignedHeaders"))
				dispatcherMessage.RequestHeaders.Add("SignedHeaders", new string[] { signedHeaders });
			else
				dispatcherMessage.RequestHeaders["SignedHeaders"] = new string[] { signedHeaders };
		}

		public bool VerifyHarimSign(DispatcherMessage dispatcherMessage, string uri, string publicKey, string queryString = null)
		{
			var requestParameters = !string.IsNullOrWhiteSpace(queryString) ?
				queryString.Split('&')
					.Select(a => new
					{
						Key = HttpUtility.UrlEncode(a.Split('=')[0]),
						Value = HttpUtility.UrlEncode(a.Split('=').Length == 2 ? a.Split('=')[1] : "")
					})
					.OrderBy(a => a.Key)
					.Select(a => a.Key + "=" + a.Value)
					.Aggregate((a, b) => a + "&" + b) : "";

			var canonicalHeaders = "\n";
			var signHeaders = dispatcherMessage.RequestHeaders.Any(a => a.Key.ToLowerInvariant() == "signedheaders")
				? dispatcherMessage.RequestHeaders.First(a => a.Key.ToLowerInvariant() == "signedheaders").Value.FirstOrDefault()?.ToString()
				: "";

			IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = new List<KeyValuePair<string, string[]>>();
			if (!string.IsNullOrWhiteSpace(signHeaders))
				filteredHeaders = dispatcherMessage.RequestHeaders
					.Where(a => signHeaders.Split(';').Contains(a.Key.ToLower()));

			if (filteredHeaders.Any())
				canonicalHeaders = filteredHeaders
										.Select(a => new { Key = a.Key.ToLower(), Value = a.Value.FirstOrDefault().ToString().Trim().Replace(" ", "").Replace("  ", "").Replace("\t", "") })
										.OrderBy(a => a.Key)
										.Select(a => a.Key + ":" + a.Value)
										.Aggregate((a, b) => a + "\n" + b) + "\n";

			var canonicalRequestParams = new[] {
				dispatcherMessage.HttpMethod.ToString().ToUpper(),
				uri,
				requestParameters,
				canonicalHeaders,
				signHeaders,
				Encoding.UTF8.GetString(dispatcherMessage.BodyBytes).ToSha256()
                //dispatcherMessage.Body.ToSha256()
            };

			var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);
			var canonicalRequest = canonicalRequestString.ToSha256();

			return canonicalRequest.Verify(dispatcherMessage.RequestHeaders.First(a => a.Key == "Signature").Value.First(), publicKey);
		}

		#endregion

		#region Transaction

		public Task<string> GenerateNewTid(ClientModel client, bool isGenerateFourPartTrxId = false)
		{
			string trxId;
			var code = 'C' + client.Id.ToString();
			var guid = Guid.NewGuid().ToString().Replace("-", "");
			if (isGenerateFourPartTrxId)
			{
				var date = DateTime.Now.ToString("yyyyMMddHHmmssfff");
				trxId = $"{code}-E{guid}-{date}-{("E" + code + guid + date).GetStringCheckSum()}";
			}
			else
				trxId = $"{code}-E{guid}-{("E" + code + guid).GetStringCheckSum()}";

			_logger.TransactionIdGenerated(trxId, client.Id);

			return Task.FromResult(trxId);
		}

		public Task<(bool IsSuccess, string TrxId)> GenerateTransactionIdBySpecialNumber(ClientModel client, string specialNumber, DateTime? dateTime = null)
		{
			(bool IsSuccess, string TrxId) result = (false, string.Empty);
			try
			{
				var code = 'C' + client?.Id.ToString();
				var randomPart = specialNumber.Replace("-", "").Replace("_", "").Replace(".", "").Replace(":", "");

				if (dateTime != null)
				{
					var strDateTime = dateTime.GetValueOrDefault().ToString("yyyyMMddHHmmssfff");

					result.TrxId = $"{code}-E{randomPart}-{strDateTime}-{("E" + code + randomPart + strDateTime).GetStringCheckSum()}";
				}
				else
					result.TrxId = $"{code}-E{randomPart}-{("E" + code + randomPart).GetStringCheckSum()}";

				_logger.TransactionIdGenerated(result.TrxId, client.Id);

				result.IsSuccess = true;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, ex.Message);
			}
			return Task.FromResult(result);
		}

		public string GetSpecialNumberByTransactionId(ClientModel client, string transactionId)
		{
			return transactionId.SplitString("-")[1].Substring(1);
		}

		public async Task<GetExistsTranasctionModel> CheckTransactionIdExistanse(string tid, ClientModel client, string requestId, bool bypassTrxDate = false)
		{
			var result = new GetExistsTranasctionModel { TransactionId = tid };

			if (client == null)
				result.RsCode = 1644;

			if (string.IsNullOrWhiteSpace(tid))
				result.RsCode = 1635;

			var tidParts = tid.Split('-');

			if (tidParts.Any(string.IsNullOrWhiteSpace))
				result.RsCode = 1644;

			if (tidParts.Length != 3 && tidParts.Length != 4)
				result.RsCode = 1644;


			if (!SystemSettings.RequestManagerOptions.ClientIdsWithoutOrgCheck.ToSafeString().Split(",").AnyNotNull(a => a == client.Id.ToString()))
				if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
					result.RsCode = 1644;

			if (tidParts.Length == 3)
			{
				if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
					result.RsCode = 1644;
			}

			if (tidParts.Length == 4)
			{
				if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
					result.RsCode = 1644;
			}
			try
			{
				ResponseMessage responseMessage = null;
				var reqContent = new BaseTransaction { TransactionId = tid, RequestId = requestId, ClientId = client.Id, BypassTrxDate = bypassTrxDate }.ToJson(true);
				if (CheckUseHttpRequestQueue())
				{
					if (SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						_logger.LogInformation("CheckExist TrxId From BTM By Queue");
						var request = new DispatcherMessageHttpReq
						{
							RequestId = requestId,
							RequestTimeout = TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout),
							BodyBytes = Encoding.UTF8.GetBytes(reqContent),
							HttpMethod = HttpMethodType.Post,
							RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
							ContentType = "application/json",
							EndPointModel = new EndPointModel { EndPointUri = SystemSettings.RequestManagerOptions.BtsCheckExistsByTrxIdUrl },
							ESBConnectionType = ESBConnectionType.PassThrough,
						};

						var qModel = CreateBtsActiveMqMessageModel(requestId, client.Id.ToSafeString(), request.RequestZone, request.ToJson(true), request.RequestTimeout);
						responseMessage = await SendingHttpRequestToProxySync(qModel);
						_logger.LogInformation($"Get Result EsbResponseTime:{responseMessage?.EsbResponseTime} ProxyResponseTime:{responseMessage?.ProxyResponseTime}");
					}
					else
						throw new Exception($"ActiveMQ is Disable Check AppSetting");
				}
				else
				{
					_logger.LogInformation("Direct Request CheckExist TrxId From BTM");
					using (var httpRequest = new HttpRequestMessage
					{
						Method = HttpMethod.Post,
						RequestUri = new Uri(SystemSettings.RequestManagerOptions.BtsCheckExistsByTrxIdUrl),
						Content = new StringContent(reqContent, Encoding.UTF8, "application/json")
					})
						responseMessage = await SendRequestAsync(httpRequest, TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout));
					_logger.LogInformation($"Get Result ResponseTime:{responseMessage?.EsbResponseTime}");
				}

				if (responseMessage != null)
				{
					if (responseMessage.IsSuccessStatusCode)
					{
						var btmResponse = responseMessage.Content.JsonDeserialize<BtmResponseModel<TransactionSmallViewModel>>();
						result.RsCode = btmResponse.RsCode;
						if (btmResponse.IsSuccess)
						{
							result.RsCode = btmResponse.ResultData?.RsCode ?? 0;
							result.IsSuccess = btmResponse.IsSuccess;
							result.IsExists = result.RsCode != 1055;
							result.Response = btmResponse.ResultData ?? new TransactionSmallViewModel();
						}
					}
					else
						_logger.LogWarning($@"httpRes StatusCode: {responseMessage.HttpStatusCode} => {((HttpStatusCode)responseMessage.HttpStatusCode).ToString()} -- httpRes IsSuccess:{responseMessage.IsSuccessStatusCode} -- Res: {responseMessage?.Content}");
				}
				else
					_logger.LogWarning("responseMessage null");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "CheckTransactionIdExistanse error " + ex.Message);
			}
			return result;
		}

		public async Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, bool isGenerateFourPartTrxId,
			int moduleApiId, string nodeKey, DateTime nodeStartDateTime, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null,
			string reqUrl = "", string TransactionKindStep = "", string requestBody = "", int? moduleId = null, string requestUrl = "", string userClaim = "", bool bypassTrxDate = false, string trackerId = "", bool irreversible = false, bool irReversibleByClient = false)
		{
			var result = new GetTranasctionModel();

			if (client == null)
				result.RsCode = 1644;
			else
			{
				if (string.IsNullOrWhiteSpace(tid))
					tid = await GenerateNewTid(client, isGenerateFourPartTrxId);
				else
				{
					var tidParts = tid.Split('-');

					if (tidParts.Any(string.IsNullOrWhiteSpace))
						result.RsCode = 1644;

					else if (tidParts.Length != 3 && tidParts.Length != 4)
						result.RsCode = 1644;

					else if (!SystemSettings.RequestManagerOptions.ClientIdsWithoutOrgCheck.ToSafeString().Split(",").AnyNotNull(a => a == client.Id.ToString()) &&
						!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
						result.RsCode = 1644;

					if (tidParts.Length == 3)
					{
						if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
							result.RsCode = 1644;
					}

					if (tidParts.Length == 4)
					{

						if (tidParts[2].Length > 20 || tidParts[2].Length < 17)
						{
							_logger.LogWarning($"InvalidTrxIdDateLength. Tid: {tid}");
							if (SystemSettings.RequestManagerOptions.ValidateTransactionIdDate)
								result.RsCode = 1644;
						}
						else
						{
							if (!ToDateTimeWithFormat(new string(tidParts[2].Take(17).ToArray()), "yyyyMMddHHmmssfff", out var trxDate) ||
								(!bypassTrxDate && SystemSettings.RequestManagerOptions.TrxArchiveDateTime.HasValue && trxDate < SystemSettings.RequestManagerOptions.TrxArchiveDateTime))
							{
								_logger.LogWarning($"InvalidTrxIdDateTime. Tid: {tid}");
								if (SystemSettings.RequestManagerOptions.ValidateTransactionIdDate)
									result.RsCode = 1644;
							}
						}

						if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
							result.RsCode = 1644;
					}
				}

				if (result.RsCode == 0)
				{
					try
					{
						result.TransactionId = tid;
						ResponseMessage responseMessage = null;
						var reqContent = new TransactionSmallInsertOrUpdateModel
						{
							TransactionId = tid,
							RequestId = requestId,
							ClientId = client.Id,
							ModuleApiId = moduleApiId,
							State = state,
							InsertDate = insertDateTime.GetValueOrDefault(DateTime.MinValue),
							ExecutorZone = QueueExecutorZoneManager.Deserialize(SystemSettings.DispatcherOptions.CurrentZone),
							TransactionKindStep = TransactionKindStep,
							RequestBody = requestBody,
							ModuleId = moduleId,
							RequestUrl = requestUrl,
							UserClaim = userClaim,
							RequesterNodeKey = nodeKey,
							RequesterNodeStartDateTime = nodeStartDateTime,
							BypassTrxDate = bypassTrxDate,
							TrackerId = trackerId,
							Reversible = !irreversible,
							IrReversibleByClient = irReversibleByClient
						}.ToJson(true);

						if (CheckUseHttpRequestQueue())
						{
							if (SystemSettings.QueueConfiguration.IsQueueEnable)
							{
								_logger.LogInformation("Get TrxId From BTS By Queue");
								var request = new DispatcherMessageHttpReq
								{
									RequestId = requestId,
									RequestTimeout = TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout),
									BodyBytes = Encoding.UTF8.GetBytes(reqContent),
									HttpMethod = HttpMethodType.Post,
									RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
									ContentType = "application/json",
									EndPointModel = new EndPointModel { EndPointUri = string.IsNullOrEmpty(reqUrl) ? SystemSettings.RequestManagerOptions.BtsTrxGetOrInsertVer01Url : reqUrl },
									ESBConnectionType = ESBConnectionType.PassThrough,
								};

								var qModel = CreateBtsActiveMqMessageModel(requestId, client.Id.ToSafeString(), request.RequestZone, request.ToJson(true), request.RequestTimeout);
								responseMessage = await SendingHttpRequestToProxySync(qModel);

								_logger.LogInformation($"Get Result EsbResTime:{responseMessage?.EsbResponseTime} ProxyResT:{responseMessage?.ProxyResponseTime}, Content: {responseMessage?.Content?.ToSafeString()}");
							}
							else
								throw new Exception("Amq is Disable Check AppSetting");
						}
						else
						{
							_logger.LogInformation("Direct Req Get TrxId From BTS");
							using (var httpRequest = new HttpRequestMessage
							{
								Method = HttpMethod.Post,
								RequestUri = new Uri(string.IsNullOrEmpty(reqUrl) ? SystemSettings.RequestManagerOptions.BtsTrxGetOrInsertVer01Url : reqUrl),
								Content = new StringContent(reqContent, Encoding.UTF8, "application/json")
							})
								responseMessage = await SendRequestAsync(httpRequest, TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout));
							_logger.LogInformation($"Get Result ResT:{responseMessage?.EsbResponseTime}");
						}

						if (responseMessage != null)
						{
							if (responseMessage.IsSuccessStatusCode)
							{
								var btmResponse = responseMessage.Content.JsonDeserialize<BtmResponseModel<TransactionSmallViewModel>>();
								result.RsCode = btmResponse.RsCode;
								if (btmResponse.IsSuccess)
								{
									result.UserClaim = btmResponse.ResultData.UserClaim;
									result.RsCode = btmResponse.ResultData?.RsCode ?? 0;
									result.IsSuccess = result.RsCode == 1;
									result.Response = btmResponse.ResultData ?? new TransactionSmallViewModel();
								}
							}
							else
								_logger.LogWarning($@"httpRes StatusCode: {responseMessage.HttpStatusCode} => {(HttpStatusCode)responseMessage.HttpStatusCode} -- httpResponse StatusCode: {responseMessage.IsSuccessStatusCode}-Res: {responseMessage?.Content}");

							result.HttpStatusCode = responseMessage.HttpStatusCode;
						}
						else
							_logger.LogWarning("responseMessage null");
					}
					catch (Exception ex)
					{
						_logger.LogError(ex, "InsertTransactionId error" + ex.Message);
					}
				}
			}
			return result;

		}

		public async Task<GetTranasctionModel> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId, TransactionKind transactionKind, string requestUrl = "", bool bypassTrxDate = false)
		{
			var result = new GetTranasctionModel();
			try
			{
				ResponseMessage responseMessage = null;
				var requestContent = new GetRequestTransactionModel
				{
					TransactionId = transactionId,
					ClientId = dispatcherMessage.ClientId,
					RequestId = dispatcherMessage.RequestId,
					TransactionKind = transactionKind.ToString(),
					BypassTrxDate = bypassTrxDate
				}.ToJson(true);

				if (CheckUseHttpRequestQueue())
				{
					if (SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						_logger.LogWithState("Get RequestTrxId From BTM By Queue", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						var request = new DispatcherMessageHttpReq
						{
							RequestId = dispatcherMessage.RequestId,
							RequestTimeout = TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout),
							BodyBytes = Encoding.UTF8.GetBytes(requestContent),
							HttpMethod = HttpMethodType.Post,
							RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
							ContentType = "application/json",
							EndPointModel = new EndPointModel { EndPointUri = string.IsNullOrEmpty(requestUrl) ? $"{SystemSettings.RequestManagerOptions.BtsUrl}Transaction/GetRequestTransactionId" : requestUrl },
							ESBConnectionType = ESBConnectionType.PassThrough
						};

						var messageModel = CreateBtsActiveMqMessageModel(dispatcherMessage.RequestId, dispatcherMessage.ClientId.ToSafeString(), request.RequestZone, request.ToJson(true), request.RequestTimeout);
						responseMessage = await SendingHttpRequestToProxySync(messageModel);

						_logger.LogWithState($"Get Result EsbResTime:{responseMessage?.EsbResponseTime} ProxyResT:{responseMessage?.ProxyResponseTime}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
					}
					else
						throw new Exception("Amq is Disable Check AppSetting");
				}
				else
				{
					_logger.LogWithState("Direct Req Get RequestTrxId From BTM ", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
					using (var httpRequest = new HttpRequestMessage
					{
						Method = HttpMethod.Post,
						RequestUri = new Uri(string.IsNullOrEmpty(requestUrl) ? $"{SystemSettings.RequestManagerOptions.BtsUrl}Transaction/GetRequestTransactionId" : requestUrl),
						Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
					})
						responseMessage = await SendRequestAsync(httpRequest, TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout));
					_logger.LogWithState($"Get Result Rest:{responseMessage?.EsbResponseTime}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
				}

				if (responseMessage != null)
				{
					if (responseMessage.IsSuccessStatusCode)
					{
						var btmResponse = responseMessage.Content.JsonDeserialize<BtmResponseModel<RequestTransactionViewModel>>();
						result.RsCode = btmResponse.RsCode;
						if (btmResponse.IsSuccess)
						{
							result.IsSuccess = result.RsCode == 1;
							result.RequestTransactionId = btmResponse.ResultData.RequestTransactionId;
						}
					}
					else
						_logger.LogWarning($@"httpRes StatusCode: {responseMessage.HttpStatusCode} => {(HttpStatusCode)responseMessage.HttpStatusCode} -- httpResponse StatusCode: {responseMessage.IsSuccessStatusCode}-Res: {responseMessage?.Content}");

					result.HttpStatusCode = responseMessage.HttpStatusCode;
				}
				else
					_logger.LogWarning("responseMessage null");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "GetRequestTransactionId error" + ex.Message);
			}

			return result;
		}

		public Task<(bool IsSuccess, int rsCode)> CheckTransactionIdFormat(string tid, ClientModel client, bool bypassTrxDate = false)
		{
			if (client == null)
				return Task.FromResult((false, 1644));

			var res = (true, 1635);
			try
			{
				var tidParts = tid.Split('-');

				if (tidParts.Any(string.IsNullOrWhiteSpace))
					return Task.FromResult((false, 1418));

				if (tidParts.Length != 3 && tidParts.Length != 4)
					return Task.FromResult((false, 1418));

				if (!SystemSettings.RequestManagerOptions.ClientIdsWithoutOrgCheck.ToSafeString().Split(",").AnyNotNull(a => a == client.Id.ToString()))
					if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
						return Task.FromResult((false, 1418));

				if (tidParts.Length == 3)
				{
					if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
						return Task.FromResult((false, 1418));
				}

				if (tidParts.Length == 4)
				{
					if (tidParts[2].Length > 20 || tidParts[2].Length < 17)
					{
						_logger.LogWarning($"InvalidTrxIdDateLength. Tid: {tid}");
						if (SystemSettings.RequestManagerOptions.ValidateTransactionIdDate)
							return Task.FromResult((false, 1644));
					}
					else
					{
						if (!ToDateTimeWithFormat(new string(tidParts[2].Take(17).ToArray()), "yyyyMMddHHmmssfff", out var trxDate) ||
							(!bypassTrxDate && SystemSettings.RequestManagerOptions.TrxArchiveDateTime.HasValue && trxDate < SystemSettings.RequestManagerOptions.TrxArchiveDateTime))
						{
							_logger.LogWarning($"InvalidTrxIdDateTime. Tid: {tid}");
							if (SystemSettings.RequestManagerOptions.ValidateTransactionIdDate)
								return Task.FromResult((false, 1644));
						}
					}


					if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
						return Task.FromResult((false, 1418));
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "CheckTransactionIdExistanse error." + ex.Message);
				return Task.FromResult((false, 0));
			}

			return Task.FromResult(res);
		}

		public async Task<(bool IsSuccess, int rsCode)> InsertNonEsbTransactionId(string tid)
		{
			if (string.IsNullOrWhiteSpace(tid))
				return (false, 1635);
			try
			{
				if (!await _context.TransactionId.AnyAsync(a => a.Id == tid))
				{
					_context.TransactionId.Add(new TransactionId { Id = tid });
					await _context.SaveChangesAsync();
					return (true, 1635);
				}
				return (false, 1056);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "InsertNonESBTransactionId error.");
				return (false, 1056);
			}
		}

		public async Task<bool> InsertTransactionMapping(string transactionId, string sequenceNumber, int clientId, string transactionDate, long internalRefnum = 0, long internalSeqCounter = 0)
		{
			try
			{
				var seqNumber = long.TryParse(sequenceNumber, out var s) ? s : 0;
				var tDate = int.TryParse(transactionDate, out var d) ? d : 0;

				var inputValue = new TransactionMapping
				{
					ClientId = clientId,
					SequenceNumber = seqNumber,
					TransactionDate = tDate,
					TransactionId = transactionId,
					InternalRefnumber = internalRefnum,
					InternalSequenceCounter = internalSeqCounter
				};
				_context.TransactionMappings.Add(inputValue);

				return await _context.SaveChangesAsync() > 0;
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, exception.Message);
				return false;
			}
		}

		public async Task<string> GetTransactionBySequenceDate(string sequenceNumber, string transactionDate)
		{
			var seqNumber = long.TryParse(sequenceNumber, out var s) ? s : 0;
			var tDate = int.TryParse(transactionDate, out var d) ? d : 0;
			string result = string.Empty;
			try
			{
				result = (await _context.TransactionMappings.FirstOrDefaultAsync(f => f.TransactionDate == tDate && f.SequenceNumber == seqNumber))?.TransactionId;
			}
			catch (Exception ex)
			{
				_logger.RequestMessageHandlerError(ex);
			}
			return result;
		}

		private bool ToDateTimeWithFormat(string input, string format, out DateTime? resultDateTime)
		{
			resultDateTime = DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : (DateTime?)null;
			return resultDateTime != null;
		}
		private bool ToDateTimeWithFormat(string input, string[] format, out DateTime? resultDateTime)
		{
			resultDateTime = DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : (DateTime?)null;
			return resultDateTime != null;
		}

		#endregion

		#region DirectHttpRequest

		public async Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout, List<TransformHeaderModel> outputTransformHeaders = null)
		{
			_logger.HttpRequestInfo($"Start Sending sReq TotalTimeOut: {timeout.TotalMilliseconds}ms");
			ResponseMessage responseMessage;
			using (var cts = new CancellationTokenSource())
			{
				var watcher = new Stopwatch();
				try
				{
					var httpClient = _httpClientFactory.GetOrCreate(httpRequest.RequestUri);
					watcher.Start();
					cts.CancelAfter(timeout);
					using (var httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cts.Token))
					{
						cts.Cancel();
						watcher.Stop();
						_logger.LogInformation($@"Request ResponseTime:{watcher.ElapsedMilliseconds}ms");
						if (httpResponse.Content.Headers?.ContentType?.MediaType == "text/html")
						{
							var responseContent = await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult("Content can not be read from response"));
							_logger.EndpointReturnedHtmlResponse(responseContent);
							throw ServiceBusServerException.EndpointReturnedHttpResponse();
						}

						if (httpResponse != null)
						{
							_logger.HttpRequestInfo($@"start Create ResponseMessage");

							responseMessage = new ResponseMessage
							{
								HttpStatusCode = (int)httpResponse.StatusCode,
								IsSuccessStatusCode = httpResponse.IsSuccessStatusCode,
								ContentType = string.Join(",", httpResponse?.Content?.Headers.ContentType),
								RequestUrl = httpRequest?.RequestUri?.AbsolutePath,

								EsbResponseTime = watcher.ElapsedMilliseconds
							};

							if (!string.IsNullOrWhiteSpace(responseMessage.ContentType) && acceptableFileTypes.Any(m => m == responseMessage.ContentType.ToLower()))
								responseMessage.Content = Convert.ToBase64String(await httpResponse.Content.ReadAsByteArrayAsync());
							else
								responseMessage.Content = await DecompressBrotliCompressedContent(httpResponse) ?? await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult(string.Empty));

							lock (_lifeCycleMonitor)
							{
								foreach (Cookie cookie in _httpClientFactory.CookieContainer.GetCookies(httpRequest.RequestUri)?.Cast<Cookie>())
									responseMessage.Cookies.Add(cookie);
							}

							if (httpResponse?.Content?.Headers.ContentEncoding != null)
								responseMessage.Headers.Add(Constants.Header.ContentEncoding, httpResponse?.Content?.Headers.ContentEncoding.ToArray());

							if (outputTransformHeaders != null)
							{
								var responseHeaders = ComputeResponseHeaders(httpResponse, outputTransformHeaders);

								foreach (var header in responseHeaders)
									responseMessage.Headers.Add(header.Key, header.Value);
							}
						}
						else
						{
							responseMessage = new ResponseMessage
							{
								IsSuccessStatusCode = false,
								HttpStatusCode = (int)HttpStatusCode.RequestTimeout,
								RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
								EsbResponseTime = watcher.ElapsedMilliseconds
							};
						}
					}
				}
				catch (TaskCanceledException tce)
				{
					watcher.Stop();
					responseMessage = new ResponseMessage
					{
						IsSuccessStatusCode = false,
						HttpStatusCode = (int)HttpStatusCode.RequestTimeout,
						RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
						EsbResponseTime = watcher.ElapsedMilliseconds
					};
					_logger.HttpRequestException($@"SendRequestAsync TaskCanceledException ResponseTime: {watcher.ElapsedMilliseconds}ms -- {tce.Message}", tce);
				}
				catch (HttpRequestException hre)
				{
					watcher.Stop();
					_logger.HttpRequestException($@"SendRequestAsync HttpRequestException ResponseTime: {watcher.ElapsedMilliseconds}ms -- {hre.Message}", hre);
					responseMessage = new ResponseMessage
					{
						IsSuccessStatusCode = false,
						HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable,
						RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
						ProxyResponseTime = watcher.ElapsedMilliseconds
					};
				}
				catch (Exception ex)
				{
					watcher.Stop();
					_logger.HttpRequestException($@"SendRequestAsync Exception Message ResponseTime: {watcher.ElapsedMilliseconds}ms -- {ex.Message}", ex);

					responseMessage = new ResponseMessage
					{
						IsSuccessStatusCode = false,
						HttpStatusCode = ex.Message != "BadComputeResponseHeaders" ? (int)HttpStatusCode.ServiceUnavailable : (int)HttpStatusCode.InternalServerError,
						RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
						ProxyResponseTime = watcher.ElapsedMilliseconds
					};
				}
			}
			_logger.HttpRequestInfo("End Sending Async Request");
			return responseMessage;
		}

		private Dictionary<string, string[]> ComputeResponseHeaders(HttpResponseMessage response, List<TransformHeaderModel> outputTransformHeaders)
		{
			var responseHeaders = new Dictionary<string, string[]>();
			try
			{
				if (SystemSettings.RequestManagerOptions.EnableNewHeaderStrategy)
				{
					Dictionary<string, string> headers = new Dictionary<string, string>();
					foreach (var transformHeader in outputTransformHeaders)
					{
						var header = response?.Headers
							.FirstOrDefault(h => Regex.IsMatch(h.Key.ToLowerInvariant(), $@"^({transformHeader.IncomingName.ToLowerInvariant()})$", RegexOptions.Multiline));

						if (header.Value.Key == null)
							header = response?.Content?.Headers
							.FirstOrDefault(h => Regex.IsMatch(h.Key.ToLowerInvariant(), $@"^({transformHeader.IncomingName.ToLowerInvariant()})$", RegexOptions.Multiline));

						if (header.Value.Key == null)
							continue;

						var outgoingName = string.IsNullOrWhiteSpace(transformHeader.OutgoingName) ? header.Value.Key : transformHeader.OutgoingName;

						if (!responseHeaders.ContainsKey(outgoingName))
							responseHeaders.Add(outgoingName, header.Value.Value?.ToArray());
						else
							responseHeaders[transformHeader.OutgoingName] = (responseHeaders[transformHeader.OutgoingName].Concat(header.Value.Value?.ToArray())).ToArray();

					}
				}
				else
				{
					foreach (var transformHeader in outputTransformHeaders)
					{
						var headerValue = new List<string>();
						var keys = response?.Headers
							.Where(h => Regex.IsMatch(h.Key.ToLowerInvariant(), $@"^({transformHeader.IncomingName.ToLowerInvariant()})$", RegexOptions.Multiline))
							.Select(h => h.Key).ToList();

						foreach (var key in keys)
							if (string.IsNullOrWhiteSpace(transformHeader.OutgoingName))
								responseHeaders.Add(key, response?.Headers.GetValues(key).ToArray());
							else
								headerValue.AddRange(response?.Headers.GetValues(key));

						if (headerValue.Count > 0)
						{
							if (!responseHeaders.ContainsKey(transformHeader.OutgoingName))
								responseHeaders.Add(transformHeader.OutgoingName, headerValue.ToArray());
							else
								responseHeaders[transformHeader.OutgoingName] = (responseHeaders[transformHeader.OutgoingName].Concat(headerValue)).ToArray();
						}
					}
				}

			}
			catch (Exception ex)
			{
				_logger.HttpRequestException(ex.Message, ex);
				throw new Exception("BadComputeResponseHeaders", ex);
			}
			return responseHeaders;
		}

		private async Task<string> DecompressBrotliCompressedContent(HttpResponseMessage httpResponse)
		{
			string responseContent = null;
			if (httpResponse?.Content?.Headers?.ContentEncoding != null && httpResponse.Content.Headers.ContentEncoding.Select(c => c.ToLower()).Contains("br"))
			{
				using var brotli = new BrotliStream(await httpResponse.Content?.ReadAsStreamAsync(), CompressionMode.Decompress);
				using var streamReader = new StreamReader(brotli);
				responseContent = await streamReader.ReadToEndAsync();
			}
			return responseContent;
		}

		#endregion

		#region ActiveMq

		public async Task<ResponseMessage> SendingHttpRequestToProxySync(IQueueSendProxyMessage model)
		{
			_logger.ManageQueueInfo("start Sending To Q SyncHttpReq");

			ResponseMessage responseMessage;
			var queue = new QueueResponse();


			try
			{
				var message = new QueueMessage
				{
					ClientId = model.QueueMessage.ClientId,
					CoRelationId = model.QueueMessage.RequestId,
					CreateDateTime = model.QueueMessage.CreateDateTime,
					DataKind = model.QueueMessage.DataKind,
					DataKindName = model.QueueMessage.DataKindName,
					ExtraData = model.QueueMessage.ExtraData,
					MessageBody = model.QueueMessage.MessageBody,
					MsgPriority = model.Priority,
					QueueName = model.QueueName.QueueName.AppendAppVersion(),
					//ReplyTo= "ESB#10", 
					TimeOut = model.TimeOut,
					TimeToLive = model.TimeToLive,
					RequestId = model.QueueMessage.RequestId,
					Properties = new List<ActiveMqProperty>()
					{
						new ActiveMqProperty(){Name= "WaitForResponse", Value= true , Type = ActiveMqPropertyType.Bool},
						new ActiveMqProperty(){Name= "DataKind", Value= model.QueueMessage.DataKindName , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "ClientId", Value= model.QueueMessage.ClientId , Type = ActiveMqPropertyType.Int},
						new ActiveMqProperty(){Name= "RequestId", Value= model.QueueMessage.RequestId , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "SenderNodeKey", Value= model.QueueMessage.SenderNodeKey , Type = ActiveMqPropertyType.String},
					}
				};

				if (model.QueueMessage.SendAckBefore != null)
					message.Properties.Add(new ActiveMqProperty() { Name = "SendAckBefore", Value = model.QueueMessage.SendAckBefore, Type = ActiveMqPropertyType.Bool });

				queue = await _dynamicHandler.SendSync(message, LogState.Trace);
				responseMessage = !string.IsNullOrWhiteSpace(queue.Response) ? queue.Response.JsonDeserialize<ResponseMessage>()
																	   : new ResponseMessage
																	   {
																		   IsSuccessStatusCode = false,
																		   HttpStatusCode = (int)HttpStatusCode.RequestTimeout
																	   };
				responseMessage.EsbResponseTime = queue.ResponseTime;
			}
			catch (Exception ex)
			{
				_logger.ManageQueueFinalException("Except Sending To Q SyncHttpReq", ex);
				responseMessage = new ResponseMessage
				{
					IsSuccessStatusCode = false,
					HttpStatusCode = (int)HttpStatusCode.InternalServerError,
					EsbResponseTime = queue.ResponseTime
				};
			}

			_logger.ManageQueueInfo("End Sending To Q SyncHttpReq");

			return responseMessage;
		}

		public async Task<ResponseMessage> SendingHttpRequestToProxyAsync(IQueueSendProxyMessage model)
		{
			_logger.ManageQueueInfo("start Sending To Q AsyncHttpReq");

			ResponseMessage responseMessage;

			try
			{
				string queue;
				if (model.QueueName.QueueName == QueueExecutorZoneManager.Get(ActiveMqQueueName.EsbAsyncRequest).QueueName)
				{
					var queueName = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
					queueName = queueName.Insert(queueName.IndexOf('?'), $"/{Environment.MachineName}");
					queue = queueName;
				}
				else
					queue = model.QueueName.QueueName;

				var message = new QueueMessage()
				{
					ClientId = model.QueueMessage.ClientId,
					CoRelationId = model.QueueMessage.RequestId,
					CreateDateTime = model.QueueMessage.CreateDateTime,
					DataKind = model.QueueMessage.DataKind,
					DataKindName = model.QueueMessage.DataKindName,
					ExtraData = model.QueueMessage.ExtraData,
					MessageBody = model.QueueMessage.MessageBody,
					MsgPriority = model.Priority,
					QueueName = queue.AppendAppVersion(),
					TimeOut = model.TimeOut,
					TimeToLive = model.TimeToLive,
					RequestId = model.QueueMessage.RequestId,
					Properties = new List<ActiveMqProperty>()
					{
						new ActiveMqProperty(){Name= "WaitForResponse", Value= false , Type = ActiveMqPropertyType.Bool},
						new ActiveMqProperty(){Name= "DataKind", Value= model.QueueMessage.DataKindName , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "ClientId", Value= model.QueueMessage.ClientId , Type = ActiveMqPropertyType.Int},
						new ActiveMqProperty(){Name= "RequestId", Value= model.QueueMessage.RequestId , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "SenderNodeKey", Value= model.QueueMessage.SenderNodeKey , Type = ActiveMqPropertyType.String},
					}
				};

				if (model.QueueMessage.SendAckBefore != null)
					message.Properties.Add(new ActiveMqProperty() { Name = "SendAckBefore", Value = model.QueueMessage.SendAckBefore, Type = ActiveMqPropertyType.Bool });


				var queueResult = await _dynamicHandler.SendAsync(message);

				if (queueResult)
				{
					responseMessage = new ResponseMessage
					{
						IsSuccessStatusCode = true,
						HttpStatusCode = (int)HttpStatusCode.OK
					};
				}
				else
				{
					responseMessage = new ResponseMessage
					{
						IsSuccessStatusCode = false,
						HttpStatusCode = (int)HttpStatusCode.InternalServerError
					};
				}
			}
			catch (Exception ex)
			{
				_logger.ManageQueueFinalException("Error Sending To Q AsyncHttpReq", ex);
				responseMessage = new ResponseMessage
				{
					IsSuccessStatusCode = false,
					HttpStatusCode = (int)HttpStatusCode.InternalServerError
				};
			}

			_logger.ManageQueueInfo("End Sending To Q AsyncHttpReq");

			return responseMessage;
		}

		public async Task<IQueueResponseModel> SendingRequestToProxySync(IQueueSendProxyMessage model)
		{
			_logger.ManageQueueInfo("start Sending To Q SyncReq");

			IQueueResponseModel responseMessage;
			QueueResponse queue = new QueueResponse();
			try
			{
				//queue = await _internalQueueHandler.SendToQueueSync(model);
				var message = new QueueMessage()
				{
					ClientId = model.QueueMessage.ClientId,
					CoRelationId = model.QueueMessage.RequestId,
					CreateDateTime = model.QueueMessage.CreateDateTime,
					DataKind = model.QueueMessage.DataKind,
					DataKindName = model.QueueMessage.DataKindName,
					ExtraData = model.QueueMessage.ExtraData,
					MessageBody = model.QueueMessage.MessageBody,
					MsgPriority = model.Priority,
					QueueName = model.QueueName.QueueName.AppendAppVersion(),
					//ReplyTo= "ESB#10", 
					TimeOut = model.TimeOut,
					TimeToLive = model.TimeToLive,
					RequestId = model.QueueMessage.RequestId,
					Properties = new List<ActiveMqProperty>()
					{
						new ActiveMqProperty(){Name= "WaitForResponse", Value= true , Type = ActiveMqPropertyType.Bool},
						new ActiveMqProperty(){Name= "DataKind", Value= model.QueueMessage.DataKindName , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "ClientId", Value= model.QueueMessage.ClientId , Type = ActiveMqPropertyType.Int},
						new ActiveMqProperty(){Name= "RequestId", Value= model.QueueMessage.RequestId , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "SenderNodeKey", Value= model.QueueMessage.SenderNodeKey , Type = ActiveMqPropertyType.String},
					}
				};

				if (model.QueueMessage.SendAckBefore != null)
					message.Properties.Add(new ActiveMqProperty() { Name = "SendAckBefore", Value = model.QueueMessage.SendAckBefore, Type = ActiveMqPropertyType.Bool });

				queue = await _dynamicHandler.SendSync(message, LogState.Trace);

				responseMessage = !string.IsNullOrWhiteSpace(queue.Response)
					? queue.Response.JsonDeserialize<QueueResponseModel>()
					: QueueResponseModel.CreateFailedModel(queue.ResponseTime, QueueResponseState.TimeOut);

				responseMessage.EsbResponseTime = queue.ResponseTime;
			}
			catch (Exception ex)
			{
				_logger.ManageQueueFinalException("Except Sending To Q SyncReq", ex);
				responseMessage = QueueResponseModel.CreateFailedModel(queue.ResponseTime, QueueResponseState.Failed);
			}

			_logger.ManageQueueInfo("End Sending To Q SyncReq");

			return responseMessage;
		}

		public async Task<IQueueResponseModel> SendingRequestToProxyAsync(IQueueSendProxyMessage model)
		{
			_logger.ManageQueueInfo("start Sending To Q AsyncReq");

			IQueueResponseModel responseMessage;

			try
			{
				//var queueResult = await _internalQueueHandler.SendToQueueAsync(model);
				var message = new QueueMessage
				{
					ClientId = model.QueueMessage.ClientId,
					CoRelationId = model.QueueMessage.RequestId,
					CreateDateTime = model.QueueMessage.CreateDateTime,
					DataKind = model.QueueMessage.DataKind,
					DataKindName = model.QueueMessage.DataKindName,
					ExtraData = model.QueueMessage.ExtraData,
					MessageBody = model.QueueMessage.MessageBody,
					MsgPriority = model.Priority,
					QueueName = model.QueueName.QueueName.AppendAppVersion(),
					TimeOut = model.TimeOut,
					TimeToLive = model.TimeToLive,
					RequestId = model.QueueMessage.RequestId,
					Properties = new List<ActiveMqProperty>()
					{
						new ActiveMqProperty(){Name= "WaitForResponse", Value= true , Type = ActiveMqPropertyType.Bool},
						new ActiveMqProperty(){Name= "DataKind", Value= model.QueueMessage.DataKindName , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "ClientId", Value= model.QueueMessage.ClientId , Type = ActiveMqPropertyType.Int},
						new ActiveMqProperty(){Name= "RequestId", Value= model.QueueMessage.RequestId , Type = ActiveMqPropertyType.String},
						new ActiveMqProperty(){Name= "SenderNodeKey", Value= model.QueueMessage.SenderNodeKey , Type = ActiveMqPropertyType.String},
					}
				};

				if (model.QueueMessage.SendAckBefore != null)
					message.Properties.Add(new ActiveMqProperty() { Name = "SendAckBefore", Value = model.QueueMessage.SendAckBefore, Type = ActiveMqPropertyType.Bool });

				var queueResult = await _dynamicHandler.SendAsync(message);

				responseMessage = queueResult ? QueueResponseModel.CreateSuccessModel() : QueueResponseModel.CreateFailedModel(0, QueueResponseState.TimeOut);
			}
			catch (Exception ex)
			{
				_logger.ManageQueueFinalException("Error Sending To Q AsyncReq", ex);
				responseMessage = QueueResponseModel.CreateFailedModel(0, QueueResponseState.Failed);
			}

			_logger.ManageQueueInfo("End Sending To Q AsyncReq");

			return responseMessage;
		}

		private IQueueSendProxyMessage CreateBtsActiveMqMessageModel(string requestId, string clientId, QueueExecutorZone queueName, string model, TimeSpan timeout)
		{
			var message = new ActiveMqProxyMessage
			{
				MessageBody = model,
				DataKind = (int)ProxyReqKind.HttpRequest,
				DataKindName = ProxyReqKind.HttpRequest.ToString(),
				RequestId = requestId
			};
			return ActiveMqSendProxyMessage.Create(message, queueName, timeout, timeout.Add(TimeSpan.FromMilliseconds(SystemSettings.QueueConfiguration.SenderCareTime)));

		}

		public async Task<bool> SendingRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model)
		{
			(var result, _) = await SendingRangeTrxToQueueBaseAsync(model);
			return result;
		}

		public async Task<(bool, BatchTransaction)> SendingRangeTrxToQueueWithBatchTransactionReturnModelAsync(IQueueSendRangeTrxMessage model)
		{
			return await SendingRangeTrxToQueueBaseAsync(model);
		}

		private async Task<(bool, BatchTransaction)> SendingRangeTrxToQueueBaseAsync(IQueueSendRangeTrxMessage model)
		{
			try
			{
				(var flagState, var batchTransaction) = await _dynamicHandler.SendRangeTrxToQueueAsync(model);
				_logger.ManageQueueInfo($"Add Transaction to Queue async Result is: {flagState}");
				return (flagState, batchTransaction);
			}
			catch (Exception ex)
			{
				_logger.ManageQueueFinalException("Exception SendingRangeToQueue Message: " + ex.Message, ex);
				return (false, null as BatchTransaction);
			}
		}

		public async Task<bool> SendingRangeTrxToQueueSync(IQueueSendRangeTrxMessage model)
		{
			(var result, _) = await SendingRangeTrxToQueueBaseSync(model);
			return result;

		}
		public async Task<(bool, BatchTransaction)> SendingRangeTrxToQueueWithBatchTransactionReturnModelSync(IQueueSendRangeTrxMessage model)
		{
			return await SendingRangeTrxToQueueBaseSync(model);

		}

		private async Task<(bool, BatchTransaction)> SendingRangeTrxToQueueBaseSync(IQueueSendRangeTrxMessage model)
		{
			try
			{
				(var response, var batchTransaction) = await _dynamicHandler.SendRangeTrxToQueueWithBatchTransactionSync(model);

				_logger.ManageQueueInfo("Add Transaction to Queue sync");
				return (true, batchTransaction);
			}
			catch (Exception ex)
			{
				_logger.ManageQueueFinalException("Exception SendingRangeToQueue Message: " + ex.Message, ex);
				return (false, null as BatchTransaction);
			}

		}

		public async Task<bool> SendingTrxToQueue(IQueueSendTrxMessage model)
		{
			bool sendingResult;
			try
			{
				//sendingResult = await _internalQueueHandler.SendTrxToQueue(model);

				var rangeTrxMessage = new ActiveMqSendTrxMessageRange(new List<IQueueTrxMessage> { model.QueueMessage }, model.QueueName);
				(sendingResult, _) = await _dynamicHandler.SendRangeTrxToQueueAsync(rangeTrxMessage);

				_logger.ManageQueueInfo("Add Trx to Queue Res: " + sendingResult);
			}
			catch (Exception ex)
			{
				sendingResult = false;
				_logger.ManageQueueFinalException($"Exception SendingTrxToQueue Message -{ex.Message}", ex);
			}
			return sendingResult;
		}

		#endregion

		#region DirectCallDataBase

		public async Task AddRequestLogSync(RequestLog requestLog)
		{
			try
			{
				_context.RequestLogs.Add(requestLog);
				await _context.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}
		}
		public static BaseContext ReqLogContext { get; set; }
		public static int ReqLogCounter { get; set; }
		public async Task AddRequestLogAsync(RequestLog requestLog)
		{
			var enableBatchRequestLogging = SystemSettings.RequestManagerOptions.EnableBatchRequestLogging;
			var requestLoggingBatchCount = SystemSettings.RequestManagerOptions.RequestLoggingBatchCount;
			if (enableBatchRequestLogging)
			{
				try
				{
					await ReqLogLock.WaitAsync();
					if (ReqLogCounter >= requestLoggingBatchCount)
					{
						await ReqLogContext.SaveChangesAsync();
						ReqLogContext.ChangeTracker.Clear();

						//StaticLogger.Logger.Information("LogsSavedChanges");
						ReqLogCounter = 0;
					}

					ReqLogCounter += 1;
					//StaticLogger.Logger.Information("LogsAdded");
					ReqLogContext.RequestLogs.Add(requestLog);

				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
					ReqLogContext.ChangeTracker.Clear();
				}
				finally
				{
					ReqLogLock.Release();
				}
			}
			else
			{
				var dataContext = BaseContext.CreateContext(new CurrentUser(), _configuration, null);
				try
				{
					dataContext.RequestLogs.Add(requestLog);
					await dataContext.SaveChangesAsync();
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, ex.Message);
				}
				finally
				{
					dataContext.Dispose();
				}
			}

		}
		#endregion

		#region SignAndHash

		public async Task<string> GenerateJwt(string certificateFingerPrint, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
		{
			try
			{
				var cachedCertificate = await _cacheService.GetKey<byte[]>(certificateFingerPrint);

				X509Certificate2 certificate;
				if (cachedCertificate == null)
				{
					var certCollectionStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
					certCollectionStore.Open(OpenFlags.ReadOnly);
					var collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
					if (collection.Count == 0)
					{
						certCollectionStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
						certCollectionStore.Open(OpenFlags.ReadOnly);
						certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
						collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);

					}

					if (collection.Count == 0)
						throw new Exception($"Specified certificate not found : {certificateFingerPrint}");

					certificate = collection[0];
					certCollectionStore.Close();
					var cert = certificate.Export(X509ContentType.Pfx, "123");
					await _cacheService.SetAsync(certificateFingerPrint, cert, null);
				}
				else

					certificate = new X509Certificate2(cachedCertificate, "123");



				var certificateString = Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None);

				if (extraHeaders == null)
					extraHeaders = new Dictionary<string, object>();

				if (addCertificateHeader)
					extraHeaders.Add("x5c", new[] { certificateString });

				var options = new JwtOptions
				{
					DetachPayload = detachPayload
				};
				var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);
				return token;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "GenerateJwtExc");
				throw;
			}

		}

		public async Task<string> SignRsa(string key, byte[] dataToSign, string algorithm, string padding = null)
		{
			string result;
			var signaturePadding = RSASignaturePadding.Pkcs1;
			try
			{
				object hashAlgorithm;
				switch (algorithm.ToUpper())
				{
					case "SHA1":
						hashAlgorithm = SHA1.Create();
						break;
					case "SHA256":
						hashAlgorithm = SHA256.Create();
						break;
					case "SHA348":
						hashAlgorithm = SHA384.Create();
						break;
					case "SHA512":
						hashAlgorithm = SHA512.Create();
						break;
					default:
						hashAlgorithm = SHA256.Create();
						break;
				}
				if (!string.IsNullOrEmpty(padding))
				{
					if (padding.ToLower() == "pkcs1")
						signaturePadding = RSASignaturePadding.Pkcs1;
					else if (padding.ToLower() == "pss")
						signaturePadding = RSASignaturePadding.Pss;
					else
						throw new Exception("Invalid Padding Name");
				}

				using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
				{
					rsa.FromXmlString(key);
					if (string.IsNullOrEmpty(padding))
						result = Convert.ToBase64String(rsa.SignData(dataToSign, hashAlgorithm));
					else
						result = Convert.ToBase64String(rsa.SignData(dataToSign, hashAlgorithm));
				}
			}
			catch (Exception ex)
			{
				throw ServiceBusClientException.SignOprationFailed(ex.Message);
			}
			return result;
		}

		public async Task<string> SignRsa(CspParameters key, byte[] dataToSign, string algorithm, string padding = null)
		{
			string result;
			var signaturePadding = RSASignaturePadding.Pkcs1;
			try
			{
				HashAlgorithmName hashAlgorithm;
				switch (algorithm.ToUpper())
				{
					case "SHA1":
						hashAlgorithm = HashAlgorithmName.SHA1;
						break;
					case "SHA256":
						hashAlgorithm = HashAlgorithmName.SHA256;
						break;
					case "SHA348":
						hashAlgorithm = HashAlgorithmName.SHA384;
						break;
					case "SHA512":
						hashAlgorithm = HashAlgorithmName.SHA512;
						break;
					default:
						hashAlgorithm = HashAlgorithmName.SHA256;
						break;
				}
				if (!string.IsNullOrEmpty(padding))
				{
					if (padding.ToLower() == "pkcs1")
						signaturePadding = RSASignaturePadding.Pkcs1;
					else if (padding.ToLower() == "pss")
						signaturePadding = RSASignaturePadding.Pss;
					else
						throw new Exception("Invalid Padding Name");
				}

				using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(key))
				{

					if (string.IsNullOrEmpty(padding))
						result = Convert.ToBase64String(rsa.SignData(dataToSign, hashAlgorithm));
					else
						result = Convert.ToBase64String(rsa.SignData(dataToSign, hashAlgorithm, signaturePadding));
				}
			}
			catch (Exception ex)
			{
				throw ServiceBusClientException.SignOprationFailed(ex.Message);
			}
			return result;
		}

		public async Task<Dictionary<string, string[]>> EsbSignRequest(Uri uri, byte[] requestBody, string apiKey)
		{
			byte[] signedData;
			Dictionary<string, string[]> header;
			var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
			var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{apiKey}#").Concat(requestBody).ToArray();
			var cs = new CspParameters { KeyContainerName = apiKey };
			using (var rsa = new RSACryptoServiceProvider(cs))
			{
				var rsaParams = rsa.ExportParameters(true);
				signedData = HashAndSignBytes(dataToSign, rsaParams);
			}
			var base64String = Convert.ToBase64String(signedData);
			header = new Dictionary<string, string[]>
			{
				{ "Signature", new[] {base64String } },
				{ "ApiKey",new[]{ apiKey } },
				{ "Accept-Version",new[]{"2"} }
			};
			_logger.LogInformation($"SignRequest {apiKey} Create.");
			return await Task.FromResult(header);
		}

		private byte[] HashAndSignBytes(byte[] dataToSign, RSAParameters key)
		{
			try
			{
				using (var rsAalg = new RSACryptoServiceProvider())
				{
					rsAalg.ImportParameters(key);
					return rsAalg.SignData(dataToSign, new SHA1CryptoServiceProvider());
				}
			}
			catch (CryptographicException e)
			{
				_logger.LogError(e, e.Message);
				throw;
			}
		}

		#endregion

		#region BtmService

		public async Task<BtsResponseIncludeHttpResponseModel<T>> DirectBtsServiceCallSync<T>(IBtmRequest model) where T : new()
		{
			var result = new BtsResponseIncludeHttpResponseModel<T>();
			try
			{
				ResponseMessage responseMessage = null;
				var reqContent = model.ToJson(true);
				if (CheckUseHttpRequestQueue())
				{
					if (SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						_logger.LogInformation("CallBtsServiceSync By Q");
						var request = new DispatcherMessageHttpReq
						{
							RequestId = model.RequestId,
							RequestTimeout = TimeSpan.FromMilliseconds(model.RequestTimeOut),
							BodyBytes = Encoding.UTF8.GetBytes(reqContent),
							HttpMethod = HttpMethodType.Post,
							RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
							ContentType = "application/json",
							EndPointModel = new EndPointModel { EndPointUri = model.RequestUrl },
							ESBConnectionType = ESBConnectionType.PassThrough,
						};

						var qModel = CreateBtsActiveMqMessageModel(model.RequestId, model.ClientId.ToSafeString(), request.RequestZone, request.ToJson(true), request.RequestTimeout);
						responseMessage = await SendingHttpRequestToProxySync(qModel);

						_logger.LogInformation($"Res CallBtsServiceSync EsbResTime: {responseMessage?.EsbResponseTime} ProxyResT: {responseMessage?.ProxyResponseTime}.");
					}
					else
						throw new Exception("Amq is Disable Check AppSetting");
				}
				else
				{
					_logger.LogInformation("Direct CallBtsServiceSync");
					using (var httpRequest = new HttpRequestMessage
					{
						Method = HttpMethod.Post,
						RequestUri = new Uri(model.RequestUrl),
						Content = new StringContent(reqContent, Encoding.UTF8, "application/json")
					})
						responseMessage = await SendRequestAsync(httpRequest, TimeSpan.FromMilliseconds(model.RequestTimeOut));
					_logger.LogInformation($"Get Result ResT: {responseMessage?.EsbResponseTime}");
				}

				if (responseMessage != null)
				{
					if (responseMessage.IsSuccessStatusCode)
					{
						result = responseMessage.Content.JsonDeserialize<BtsResponseIncludeHttpResponseModel<T>>();
						_logger.LogInformation($"Res BtsServiceCallSync RsCode:{result.RsCode}");
					}
					else
					{
						result.RsCode = (HttpStatusCode)responseMessage.HttpStatusCode == HttpStatusCode.RequestTimeout ? 804 : 805;
						_logger.LogWarning($@"Res BtsServiceCallSync StatusCode: {responseMessage.HttpStatusCode} => {((HttpStatusCode)responseMessage.HttpStatusCode).ToString()} -- httpResponse StatusCode: {responseMessage.IsSuccessStatusCode}, Res: {responseMessage?.Content}.");
					}
				}
				else
				{
					result.RsCode = 805;
					responseMessage = new ResponseMessage { HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable };
					_logger.LogWarning("Res BtsServiceCallSync responseMessage null");
				}

				result.HttResponse = responseMessage;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "BtsServiceCallSync error" + ex.Message);
			}
			return result;
		}
		public async Task<BtsResponseIncludeHttpResponseModel<T>> DirectBtmServiceCallAsync<T>(IBtmRequest model) where T : new()
		{
			var result = new BtsResponseIncludeHttpResponseModel<T>();
			try
			{
				ResponseMessage responseMessage = null;
				var reqContent = model.ToJson(true);
				if (CheckUseHttpRequestQueue())
				{
					if (SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						_logger.LogInformation("CallBtmServiceAsync By Q");
						var request = new DispatcherMessageHttpReq
						{
							RequestId = model.RequestId,
							RequestTimeout = TimeSpan.FromMilliseconds(model.RequestTimeOut),
							BodyBytes = Encoding.UTF8.GetBytes(reqContent),
							HttpMethod = HttpMethodType.Post,
							RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
							ContentType = "application/json",
							EndPointModel = new EndPointModel { EndPointUri = model.RequestUrl },
							ESBConnectionType = ESBConnectionType.PassThrough,
						};

						var qModel = CreateBtsActiveMqMessageModel(model.RequestId, model.ClientId.ToSafeString(), request.RequestZone, request.ToJson(true), request.RequestTimeout);
						responseMessage = await SendingHttpRequestToProxyAsync(qModel);

						_logger.LogInformation($"Res CallBtmServiceAsync EsbResTime:{responseMessage?.EsbResponseTime} ProxyResT:{responseMessage?.ProxyResponseTime}");
					}
					else
						throw new Exception("Amq is Disable Check AppSetting");
				}
				else
				{
					_logger.LogInformation("Direct CallBtmServiceAsync BTM ");
					using (var httpRequest = new HttpRequestMessage
					{
						Method = HttpMethod.Post,
						RequestUri = new Uri(model.RequestUrl),
						Content = new StringContent(reqContent, Encoding.UTF8, "application/json")
					})
						responseMessage = await SendRequestAsync(httpRequest, TimeSpan.FromMilliseconds(model.RequestTimeOut));
					_logger.LogInformation($"Get Result ResT:{responseMessage?.EsbResponseTime}");
				}

				if (responseMessage != null)
				{
					if (responseMessage.IsSuccessStatusCode)
					{
						result = responseMessage.Content.JsonDeserialize<BtsResponseIncludeHttpResponseModel<T>>();
						_logger.LogInformation($"Res BtmServiceCallAsync RsCode:{result.RsCode}");
					}
					else
					{
						result.RsCode = (HttpStatusCode)responseMessage.HttpStatusCode == HttpStatusCode.RequestTimeout ? 804 : 805;
						_logger.LogWarning($@"Res BtmServiceCallAsync StatusCode: {responseMessage.HttpStatusCode} => {((HttpStatusCode)responseMessage.HttpStatusCode).ToString()} -- httpResponse StatusCode:{responseMessage.IsSuccessStatusCode}-Res: {responseMessage?.Content}");
					}
				}
				else
				{
					result.RsCode = 805;
					responseMessage = new ResponseMessage { HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable };
					_logger.LogWarning("Res BtmServiceCallAsync responseMessage null");
				}

				result.HttResponse = responseMessage;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "BtmServiceCallAsync error" + ex.Message);
			}
			return result;
		}

		#endregion

		#region Comments
		//public async Task<ArdPaymentInvoiceModel> AddArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice, int cacheExpirationTime)
		//{
		//    //var inputValue = _mapper.Map<ArdPaymentInvoice>(paymentInvoice);
		//    //_context.ArdPaymentInvoices.Add(inputValue);
		//    //int result = await _context.SaveChangesAsync();
		//    //paymentInvoice = _mapper.Map<ArdPaymentInvoiceModel>(inputValue);
		//    //if (result > 0)
		//    //{
		//    //    var client = await _cacheService.GetClientByIdAsync(paymentInvoice.ClientId);
		//    //    paymentInvoice.ClientName = client.Name;
		//    //    await _cacheService.AddOrUpdateArdPaymentInvoiceId(paymentInvoice, cacheExpirationTime);
		//    //}
		//    return paymentInvoice;
		//}

		//public async Task<ArdPaymentInvoiceModel> GetArdPaymentInvoiceByTokenId(int clientid, string tokenid)
		//{
		//    var invoice = await _cacheService.GetArdPaymentInvoiceById(clientid, tokenid);
		//    //if (invoice == null)
		//    //{
		//    //    var _invoice = _context.ArdPaymentInvoices.SingleOrDefault(i => i.TokenId == tokenid);
		//    //    invoice = _mapper.Map<ArdPaymentInvoiceModel>(_invoice);
		//    //}
		//    return invoice;
		//}

		//public async Task<int> UpdateArdPaymentInvoiceState(ArdPaymentInvoiceModel invoiceModel, int? cacheExpirationTime = null)
		//{

		//    await _cacheService.AddOrUpdateArdPaymentInvoiceId(invoiceModel, cacheExpirationTime);
		//    //var entity = _context.ArdPaymentInvoices.Find(invoiceModel.InvoiceId);
		//    //if (entity != null)
		//    //{
		//    //    var item = _mapper.Map<ArdPaymentInvoice>(invoiceModel);
		//    //    _context.Entry(entity).CurrentValues.SetValues(item);
		//    //    return await _context.SaveChangesAsync();
		//    //}
		//    //else
		//     return 1; 
		//}

		//public async Task<ModuleEndpointCertificateModel> GetModuleEndpointAsync(int moduleEndpointId)
		//{
		//    ModuleEndpointCertificateModel moduleEndpointCacheResult = await _cacheService.GetModuleEndpointAsync(moduleEndpointId);
		//    if (moduleEndpointCacheResult == null)
		//    {
		//        _logger?.GetModuleEndpointFromDB(moduleEndpointId);

		//        ModuleEndpointCertificateModel moduleEndpoint = await _context.ModuleEndPoints
		//            .Where(m => m.Id == moduleEndpointId)
		//            .Select(m => new ModuleEndpointCertificateModel
		//            {
		//                Id = m.Id,
		//                SSLPolicy = m.SSLPolicy,
		//                Certificate = m.Certificate
		//            })
		//            .FirstOrDefaultAsync();

		//        await _cacheService.AddOrUpdateModuleEndpointAsync(moduleEndpoint);
		//        return moduleEndpoint;
		//    }

		//    return moduleEndpointCacheResult;
		//}









		//private SubscriptionApiModel FindSubscriptionApi(ModuleModel module, List<SubscriptionApiModel> subscriptionApis, HttpMethodType requestMethodType, Uri requestUri)
		//{
		//    SubscriptionApiModel subscriptionApi = null;
		//    foreach (var item in subscriptionApis)
		//    {
		//        var moduleApiModel = module.ModuleApis.Find(a => a.Id == item.ModuleApiId && a.MethodType == requestMethodType);
		//        if (moduleApiModel == null)
		//            continue;

		//        var apiUrl = moduleApiModel.ApiUrl.Trim();
		//        if (module.ModuleEndPoints == null || module.ModuleEndPoints.Count == 0)
		//            throw ServiceBusServerException.NotFoundModuleEndpoint(module.Id);
		//        if (CheckApiUrlIsValid(apiUrl, requestUri.PathAndQuery, module.Id, module.ModuleSection, module.ModuleEndPoints, module.ModuleType))
		//            subscriptionApi = item;
		//        break;
		//    }
		//    return subscriptionApi;
		//}











		//public async Task SendTransactionToQueue(Transaction transaction)
		//{
		//    //var maxRetryAttempts = _options.ActiveMQMaxRetryAttempts;
		//    //var pauseBetweenFailures = TimeSpan.FromSeconds(_options.ActiveMQPauseBetweenFailures);
		//    //var timeoutInSec = _options.ActiveMQTimeoutInSeconds;

		//    //var retryPolicy = Policy
		//    //    .Handle<Exception>()
		//    //    .WaitAndRetryAsync(
		//    //        maxRetryAttempts,
		//    //        i => pauseBetweenFailures,
		//    //        (exception, timeSpan, retryCount, context) => ManageRetryException(exception, timeSpan, retryCount, context));

		//    //var timeOutPolicy = Policy
		//    //    .TimeoutAsync(
		//    //        timeoutInSec,
		//    //        TimeoutStrategy.Pessimistic,
		//    //        (context, timeSpan, task) => ManageTimeoutException(context, timeSpan, task));
		//    /*var fallBackPolicy = Policy.Handle<Exception>().FallbackAsync(
		//                    (exception, context, ct) => ManageFinalException(exception, context, ct),
		//                    (exception, context) => ManageFinalException(exception, context, CancellationToken.None));*/

		//    //var policyWrap = Policy.WrapAsync(timeOutPolicy);
		//    //_logger.ManageQueueInfo("call SendTransactionListToQueue For add Transaction Call(ExecuteSendingTransactionToQueue): Set TimeOut to:" + timeoutInSec + " sec");
		//    //await policyWrap.ExecuteAsync(async (context) => await ExecuteSendingTransactionToQueue(transaction), CancellationToken.None);

		//    _logger.ManageQueueInfo("Start call SendTransactionListToQueue For add Transaction Call(ExecuteSendingTransactionToQueue)");
		//    await ExecuteSendingTransactionToQueue(transaction);
		//    _logger.ManageQueueInfo("End call SendTransactionListToQueue For add Transaction Call(ExecuteSendingTransactionToQueue)");

		//}

		//public async Task SendTransactionListToQueue(IList<Transaction> transactions, string QueueName)
		//{
		//    //var maxRetryAttempts = _options.ActiveMQMaxRetryAttempts;
		//    //var pauseBetweenFailures = TimeSpan.FromSeconds(_options.ActiveMQPauseBetweenFailures);
		//    // var timeoutInSec = _options.ActiveMQTimeoutInSeconds;
		//    //var retryPolicy = Policy
		//    //                .Handle<Exception>()
		//    //                .WaitAndRetryAsync(
		//    //                    maxRetryAttempts,
		//    //                    i => pauseBetweenFailures,
		//    //                    (exception, timeSpan, retryCount, context) => ManageRetryException(exception, timeSpan, retryCount, context));

		//    //var timeOutPolicy = Policy
		//    //    .TimeoutAsync(
		//    //        timeoutInSec,
		//    //        TimeoutStrategy.Pessimistic,
		//    //        (context, timeSpan, task) => ManageTimeoutException(context, timeSpan, task));

		//    //var policyWrap = Policy.WrapAsync(timeOutPolicy);
		//    //_logger.ManageQueueInfo("call SendTransactionListToQueue For add Transaction List Call(ExecuteSendingTransactionToQueue): Set TimeOut to:" + timeoutInSec+" sec");
		//    //await policyWrap.ExecuteAsync(async (context) => await ExecuteSendingTransactionToQueue(transactions, QueueName), CancellationToken.None);

		//    _logger.ManageQueueInfo("Start call SendTransactionListToQueue For add Transaction List Call(ExecuteSendingTransactionToQueue)");
		//    await ExecuteSendingTransactionToQueue(transactions, QueueName);
		//    _logger.ManageQueueInfo("End call SendTransactionListToQueue For add Transaction List Call(ExecuteSendingTransactionToQueue)");
		//}

		//private async Task ExecuteSendingTransactionToQueue(Transaction transaction)
		//{
		//    var timeoutInSec = _queueConfig.InsertWaitTime;
		//    Uri connecturi = new Uri(_queueConfig.ConnectionUri);
		//    IConnectionFactory factory = new NMSConnectionFactory(connecturi);
		//    using (IConnection connection = factory.CreateConnection())
		//    {
		//        using (ISession session = connection.CreateSession(AcknowledgementMode.ClientAcknowledge))
		//        {
		//            using (IDestination destination = SessionUtil.GetDestination(session, _queueConfig.TransactionQueueName))
		//            {
		//                using (IMessageProducer producer = session.CreateProducer(destination))
		//                {
		//                    connection.Start();
		//                    _logger.ManageQueueInfo("Start Connection To ADD Transaction in Queue:");
		//                    producer.DeliveryMode = MsgDeliveryMode.Persistent;
		//                    producer.RequestTimeout = TimeSpan.FromSeconds(timeoutInSec);
		//                    producer.TimeToLive = TimeSpan.MaxValue;
		//                    var transactionMessage = new Transaction
		//                    {
		//                        TransactionId = transaction.TransactionId,
		//                        ClientId = transaction.ClientId,
		//                        State = transaction.State
		//                    }.ToJson();
		//                    _logger.ManageQueueInfo("Create Transaction Message For Queue:" + transactionMessage);
		//                    var request = session.CreateTextMessage(transactionMessage);
		//                    request.Properties["data"] = transaction.TransactionObject.ToJson();
		//                    request.Properties["datatype"] = transaction.TransactionObject.GetType().Name;
		//                    request.NMSDeliveryMode = MsgDeliveryMode.Persistent;
		//                    request.NMSPriority = MsgPriority.Highest;
		//                    await Task.Run(() => producer.Send(request));
		//                    _logger.ManageQueueInfo("Add Transaction To Queue:" + transaction.TransactionId);
		//                    _logger.ManageQueueInfo("End Connection To ADD Transaction in Queue:");
		//                }
		//            }
		//        }
		//    }
		//}

		//private async Task ExecuteSendingTransactionToQueue(IList<Transaction> transactions, string queueName)
		//{
		//    var timeoutInSec = _queueConfig.InsertWaitTime;
		//    Uri connecturi = new Uri(_queueConfig.ConnectionUri);
		//    IConnectionFactory factory = new NMSConnectionFactory(connecturi);
		//    using (IConnection connection = factory.CreateConnection())
		//    {
		//        using (ISession session = connection.CreateSession(AcknowledgementMode.ClientAcknowledge))
		//        {
		//            using (IDestination destination = SessionUtil.GetDestination(session, queueName))
		//            {
		//                using (IMessageProducer producer = session.CreateProducer(destination))
		//                {
		//                    connection.Start();
		//                    _logger.ManageQueueInfo("Start Connection To ADD Transaction List in Queue:");
		//                    foreach (var transaction in transactions)
		//                    {
		//                        producer.DeliveryMode = MsgDeliveryMode.Persistent;
		//                        producer.RequestTimeout = TimeSpan.FromSeconds(timeoutInSec);
		//                        producer.TimeToLive = TimeSpan.MaxValue;
		//                        var transactionMessage = new Transaction
		//                        {
		//                            TransactionId = transaction.TransactionId,
		//                            ClientId = transaction.ClientId,
		//                            State = transaction.State
		//                        }.ToJson();
		//                        _logger.ManageQueueInfo("Create Transaction Message For Queue:" + transactionMessage);
		//                        var request = session.CreateTextMessage(transactionMessage);
		//                        if (transaction.TransactionObject != null)
		//                        {
		//                            request.Properties["data"] = transaction.TransactionObject.ToJson();
		//                            request.Properties["datatype"] = transaction.TransactionObject.GetType().Name;
		//                        }
		//                        request.NMSDeliveryMode = MsgDeliveryMode.Persistent;
		//                        request.NMSPriority = MsgPriority.Highest;
		//                        await Task.Run(() => producer.Send(request));
		//                        _logger.ManageQueueInfo("Add Transaction To Queue:" + transaction.TransactionId);
		//                    }
		//                    _logger.ManageQueueInfo("End Connection To ADD Transaction List in Queue:");
		//                }
		//            }
		//        }
		//    }
		//}
		//private void ManageRetryException(Exception exception, TimeSpan timeSpan, int retryCount, Context context)
		//{
		//    var action = context != null && context.Any() ? context.First().Key : "unknown method";
		//    var actionDescription = context != null && context.Any() ? context.First().Value : "unknown description";
		//    var msg = $"Retry n°{retryCount} of {action} ({actionDescription}) : {exception.Message}";
		//    _logger.ManageQueueRetryException(msg, exception);
		//}

		//private Task ManageTimeoutException(Context context, TimeSpan timeSpan, Task task)
		//{
		//    var action = context != null && context.Any() ? context.First().Key : "unknown method";
		//    var actionDescription = context != null && context.Any() ? context.First().Value : "unknown description";

		//    task.ContinueWith(t =>
		//    {
		//        if (t.IsFaulted)
		//        {
		//            var msg = $"Running {action} ({actionDescription}) but the execution timed out after {timeSpan.TotalSeconds} seconds, eventually terminated with: {t.Exception}.";
		//            _logger.ManageQueueTimeoutException(msg);
		//        }
		//        else if (t.IsCanceled)
		//        {
		//            var msg = $"Running {action} ({actionDescription}) but the execution timed out after {timeSpan.TotalSeconds} seconds, task cancelled.";
		//            _logger.ManageQueueTimeoutException(msg);
		//        }
		//    });

		//    return task;
		//}

		//private async Task ManageFinalException(Exception exception, Context context, CancellationToken ct)
		//{
		//    var action = context != null ? context.First().Key : "unknown method";
		//    var actionDescription = context != null ? context.First().Value : "unknown description";

		//    var msg = $"{action} ({actionDescription})  failed to completed, eventually terminated with: {exception}";
		//    _logger.ManageQueueInfo(msg);
		//}



		//public async Task SendTransactionToQueue(Transaction transaction)
		//{
		//    //var maxRetryAttempts = _options.ActiveMQMaxRetryAttempts;
		//    //var pauseBetweenFailures = TimeSpan.FromSeconds(_options.ActiveMQPauseBetweenFailures);
		//    //var timeoutInSec = _options.ActiveMQTimeoutInSeconds;

		//    //var retryPolicy = Policy
		//    //    .Handle<Exception>()
		//    //    .WaitAndRetryAsync(
		//    //        maxRetryAttempts,
		//    //        i => pauseBetweenFailures,
		//    //        (exception, timeSpan, retryCount, context) => ManageRetryException(exception, timeSpan, retryCount, context));

		//    //var timeOutPolicy = Policy
		//    //    .TimeoutAsync(
		//    //        timeoutInSec,
		//    //        TimeoutStrategy.Pessimistic,
		//    //        (context, timeSpan, task) => ManageTimeoutException(context, timeSpan, task));
		//    /*var fallBackPolicy = Policy.Handle<Exception>().FallbackAsync(
		//                    (exception, context, ct) => ManageFinalException(exception, context, ct),
		//                    (exception, context) => ManageFinalException(exception, context, CancellationToken.None));*/

		//    //var policyWrap = Policy.WrapAsync(timeOutPolicy);
		//    //_logger.ManageQueueInfo("call SendTransactionListToQueue For add Transaction Call(ExecuteSendingTransactionToQueue): Set TimeOut to:" + timeoutInSec + " sec");
		//    //await policyWrap.ExecuteAsync(async (context) => await ExecuteSendingTransactionToQueue(transaction), CancellationToken.None);

		//    _logger.ManageQueueInfo("Start call SendTransactionListToQueue For add Transaction Call(ExecuteSendingTransactionToQueue)");
		//    await ExecuteSendingTransactionToQueue(transaction);
		//    _logger.ManageQueueInfo("End call SendTransactionListToQueue For add Transaction Call(ExecuteSendingTransactionToQueue)");

		//}

		//public async Task SendTransactionListToQueue(IList<Transaction> transactions, string QueueName)
		//{
		//    //var maxRetryAttempts = _options.ActiveMQMaxRetryAttempts;
		//    //var pauseBetweenFailures = TimeSpan.FromSeconds(_options.ActiveMQPauseBetweenFailures);
		//    // var timeoutInSec = _options.ActiveMQTimeoutInSeconds;
		//    //var retryPolicy = Policy
		//    //                .Handle<Exception>()
		//    //                .WaitAndRetryAsync(
		//    //                    maxRetryAttempts,
		//    //                    i => pauseBetweenFailures,
		//    //                    (exception, timeSpan, retryCount, context) => ManageRetryException(exception, timeSpan, retryCount, context));

		//    //var timeOutPolicy = Policy
		//    //    .TimeoutAsync(
		//    //        timeoutInSec,
		//    //        TimeoutStrategy.Pessimistic,
		//    //        (context, timeSpan, task) => ManageTimeoutException(context, timeSpan, task));

		//    //var policyWrap = Policy.WrapAsync(timeOutPolicy);
		//    //_logger.ManageQueueInfo("call SendTransactionListToQueue For add Transaction List Call(ExecuteSendingTransactionToQueue): Set TimeOut to:" + timeoutInSec+" sec");
		//    //await policyWrap.ExecuteAsync(async (context) => await ExecuteSendingTransactionToQueue(transactions, QueueName), CancellationToken.None);

		//    _logger.ManageQueueInfo("Start call SendTransactionListToQueue For add Transaction List Call(ExecuteSendingTransactionToQueue)");
		//    await ExecuteSendingTransactionToQueue(transactions, QueueName);
		//    _logger.ManageQueueInfo("End call SendTransactionListToQueue For add Transaction List Call(ExecuteSendingTransactionToQueue)");
		//}

		//private async Task ExecuteSendingTransactionToQueue(Transaction transaction)
		//{
		//    var timeoutInSec = _queueConfig.InsertWaitTime;
		//    Uri connecturi = new Uri(_queueConfig.ConnectionUri);
		//    IConnectionFactory factory = new NMSConnectionFactory(connecturi);
		//    using (IConnection connection = factory.CreateConnection())
		//    {
		//        using (ISession session = connection.CreateSession(AcknowledgementMode.ClientAcknowledge))
		//        {
		//            using (IDestination destination = SessionUtil.GetDestination(session, _queueConfig.TransactionQueueName))
		//            {
		//                using (IMessageProducer producer = session.CreateProducer(destination))
		//                {
		//                    connection.Start();
		//                    _logger.ManageQueueInfo("Start Connection To ADD Transaction in Queue:");
		//                    producer.DeliveryMode = MsgDeliveryMode.Persistent;
		//                    producer.RequestTimeout = TimeSpan.FromSeconds(timeoutInSec);
		//                    producer.TimeToLive = TimeSpan.MaxValue;
		//                    var transactionMessage = new Transaction
		//                    {
		//                        TransactionId = transaction.TransactionId,
		//                        ClientId = transaction.ClientId,
		//                        State = transaction.State
		//                    }.ToJson();
		//                    _logger.ManageQueueInfo("Create Transaction Message For Queue:" + transactionMessage);
		//                    var request = session.CreateTextMessage(transactionMessage);
		//                    request.Properties["data"] = transaction.TransactionObject.ToJson();
		//                    request.Properties["datatype"] = transaction.TransactionObject.GetType().Name;
		//                    request.NMSDeliveryMode = MsgDeliveryMode.Persistent;
		//                    request.NMSPriority = MsgPriority.Highest;
		//                    await Task.Run(() => producer.Send(request));
		//                    _logger.ManageQueueInfo("Add Transaction To Queue:" + transaction.TransactionId);
		//                    _logger.ManageQueueInfo("End Connection To ADD Transaction in Queue:");
		//                }
		//            }
		//        }
		//    }
		//}

		//private async Task ExecuteSendingTransactionToQueue(IList<Transaction> transactions, string queueName)
		//{
		//    var timeoutInSec = _queueConfig.InsertWaitTime;
		//    Uri connecturi = new Uri(_queueConfig.ConnectionUri);
		//    IConnectionFactory factory = new NMSConnectionFactory(connecturi);
		//    using (IConnection connection = factory.CreateConnection())
		//    {
		//        using (ISession session = connection.CreateSession(AcknowledgementMode.ClientAcknowledge))
		//        {
		//            using (IDestination destination = SessionUtil.GetDestination(session, queueName))
		//            {
		//                using (IMessageProducer producer = session.CreateProducer(destination))
		//                {
		//                    connection.Start();
		//                    _logger.ManageQueueInfo("Start Connection To ADD Transaction List in Queue:");
		//                    foreach (var transaction in transactions)
		//                    {
		//                        producer.DeliveryMode = MsgDeliveryMode.Persistent;
		//                        producer.RequestTimeout = TimeSpan.FromSeconds(timeoutInSec);
		//                        producer.TimeToLive = TimeSpan.MaxValue;
		//                        var transactionMessage = new Transaction
		//                        {
		//                            TransactionId = transaction.TransactionId,
		//                            ClientId = transaction.ClientId,
		//                            State = transaction.State
		//                        }.ToJson();
		//                        _logger.ManageQueueInfo("Create Transaction Message For Queue:" + transactionMessage);
		//                        var request = session.CreateTextMessage(transactionMessage);
		//                        if (transaction.TransactionObject != null)
		//                        {
		//                            request.Properties["data"] = transaction.TransactionObject.ToJson();
		//                            request.Properties["datatype"] = transaction.TransactionObject.GetType().Name;
		//                        }
		//                        request.NMSDeliveryMode = MsgDeliveryMode.Persistent;
		//                        request.NMSPriority = MsgPriority.Highest;
		//                        await Task.Run(() => producer.Send(request));
		//                        _logger.ManageQueueInfo("Add Transaction To Queue:" + transaction.TransactionId);
		//                    }
		//                    _logger.ManageQueueInfo("End Connection To ADD Transaction List in Queue:");
		//                }
		//            }
		//        }
		//    }
		//}
		//private void ManageRetryException(Exception exception, TimeSpan timeSpan, int retryCount, Context context)
		//{
		//    var action = context != null && context.Any() ? context.First().Key : "unknown method";
		//    var actionDescription = context != null && context.Any() ? context.First().Value : "unknown description";
		//    var msg = $"Retry n°{retryCount} of {action} ({actionDescription}) : {exception.Message}";
		//    _logger.ManageQueueRetryException(msg, exception);
		//}

		//private Task ManageTimeoutException(Context context, TimeSpan timeSpan, Task task)
		//{
		//    var action = context != null && context.Any() ? context.First().Key : "unknown method";
		//    var actionDescription = context != null && context.Any() ? context.First().Value : "unknown description";

		//    task.ContinueWith(t =>
		//    {
		//        if (t.IsFaulted)
		//        {
		//            var msg = $"Running {action} ({actionDescription}) but the execution timed out after {timeSpan.TotalSeconds} seconds, eventually terminated with: {t.Exception}.";
		//            _logger.ManageQueueTimeoutException(msg);
		//        }
		//        else if (t.IsCanceled)
		//        {
		//            var msg = $"Running {action} ({actionDescription}) but the execution timed out after {timeSpan.TotalSeconds} seconds, task cancelled.";
		//            _logger.ManageQueueTimeoutException(msg);
		//        }
		//    });

		//    return task;
		//}

		//private async Task ManageFinalException(Exception exception, Context context, CancellationToken ct)
		//{
		//    var action = context != null ? context.First().Key : "unknown method";
		//    var actionDescription = context != null ? context.First().Value : "unknown description";

		//    var msg = $"{action} ({actionDescription})  failed to completed, eventually terminated with: {exception}";
		//    _logger.ManageQueueInfo(msg);
		//}

		//[Obsolete("IsValidAuthenticate is deprecated, please use Mediator.CIF.IsValidAccountNumber instead.")]
		//public async Task<(bool IsSuccess, string Content)> IsValidAccountNumber(string customerNumber, string accountNumber)
		//{
		//    (bool IsSuccess, string Content) result = (false, string.Empty);
		//    var mediatorOptions = await GetMediatorServiceOptions();
		//    var isItMock = mediatorOptions["IsItMock"].ToSafeBool();
		//    if (!isItMock)
		//    {
		//        string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
		//        string corePassword = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
		//        string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
		//        string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
		//        string coreHttpUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];
		//        try
		//        {
		//            //var body = $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
		//            //            <list version=""2"">
		//            //                <usecases username=""{username}"" password=""{corePassword}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
		//            //                <usecase name=""get-customer-account-list"">
		//            //                    <parameter key=""customerId"" value=""{customerNumber}"" type=""constant""/>
		//            //                </usecase>
		//            //                </usecases>
		//            //            </list>";

		//            var body = $@"<list>
		//                            <usecases username=""{username}"" password=""{corePassword}"" ip = ""{ip}"" addressmode =""relative""
		//                            basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
		//                            <usecase usePattern=""true"" pattern=""get-customer-deposits-info-light-summary.txt"" subsystem=""deposit"" name=""get-customer-deposits-info-light"">
		//                            <request no=""1"">
		//                            <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
		//                            </request>
		//                            </usecase>
		//                            </usecases>
		//                            </list>";

		//            var responseContent = await MakeDirectCoreServiceCall(body, coreHttpUrl);

		//            dynamic serializedResult = null;
		//            await Policy<dynamic>
		//                .Handle<InvalidOperationException>()
		//                .FallbackAsync(async (cancellationToken) => serializedResult = await responseContent.XmlDeserialize<GeneralVO>())
		//                .ExecuteAsync(async () => serializedResult = await responseContent.XmlDeserialize<CustomerDepositsInfoVO>());//ResponseCoreModel>());

		//            if (serializedResult is CustomerDepositsInfoVO)
		//            {
		//                var castModel = (serializedResult as CustomerDepositsInfoVO);
		//                if (castModel.RsCode.ToLower() == "de_01")
		//                    result.IsSuccess = castModel.DepositInfoVOs.DepositInfoLightVO.Any(x => x.DepositNumber == accountNumber || x.DepositIban?.ToUpper() == accountNumber.ToUpper());
		//                result.Content = responseContent;
		//            }
		//            else
		//            {
		//                result = (false, responseContent);
		//            }
		//        }
		//        catch (Exception ex)
		//        {

		//            _logger.LogError(ex, "IsValidAccountNumber error.");
		//            result = (false, string.Empty);
		//        }
		//    }
		//    else
		//        result = (true, string.Empty);

		//    return result;
		//}

		//[Obsolete("IsValidAuthenticate is deprecated, please use Mediator.CIF.IsValidAuthenticate instead.")]
		//public async Task<(bool IsSuccess, string Content)> IsValidAuthenticate(string depositNumber, string password)
		//{
		//    (bool IsSuccess, string Content) result = (false, string.Empty);
		//    var mediatorOptions = await GetMediatorServiceOptions();
		//    var isItMock = mediatorOptions["IsItMock"].ToSafeBool();
		//    if (!isItMock)
		//    {
		//        string bakerServiceUrl = mediatorOptions["BakerServiceUrl"];
		//        try
		//        {
		//            var body = $@"<?xml version=""1.0"" encoding=""utf-8""?>
		//            <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
		//              <soap:Header>
		//              </soap:Header>
		//              <soap:Body>
		//                <AuthenticateByDepositNumber xmlns=""http://baker.org/"">
		//                  <depositNumber>{depositNumber}</depositNumber>
		//                  <password>{password}</password>
		//                </AuthenticateByDepositNumber>
		//              </soap:Body>
		//            </soap:Envelope>";

		//            var httpRequest = new HttpRequestMessage
		//            {
		//                Method = new HttpMethod("POST"),
		//                RequestUri = new Uri(bakerServiceUrl),
		//                Content = new StringContent(body, Encoding.UTF8, "text/xml")
		//            };

		//            string endpointResponse = await MakeDirectHttpServiceCall(httpRequest);// body, BakerServiceUrl);

		//            var model = await endpointResponse.XmlDeserialize<ResponseModel>();
		//            result.IsSuccess = model.Body.AuthenticateByDepositNumberResponse.AuthenticateByDepositNumberResult.ResultCode == "Success";
		//            result.Content = endpointResponse;
		//        }
		//        catch (Exception ex)
		//        {
		//            _logger.LogError(ex, "IsValidAuthenticate error.");
		//            result = (false, string.Empty);
		//        }
		//    }
		//    else
		//        result = (true, string.Empty);


		//    return result;
		//}

		//public async Task<(bool IsSuccess, string Content)> GetCustomerDepositsAmount(string depositNumber)
		//{
		//    (bool IsSuccess, string Content) result = (false, string.Empty);
		//    var mediatorOptions = await GetMediatorServiceOptions();
		//    string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
		//    string corePassword = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
		//    string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
		//    string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
		//    string coreHttpUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];
		//    try
		//    {
		//        var body = $@"<?xml version=""1.0"" encoding=""UTF-8""?>                    
		//                        <list>
		//                        <usecases username=""{username}"" password=""{corePassword}"" currentBranch=""{currentBranch}"" ip=""{ip}"" basedir=""/resources/service_patterns"" addressmode=""relative"">
		//                        <usecase pattern=""view-deposit-amount.txt"" subsystem=""deposit"" name=""VIEW_DEPOSIT_AMOUNT"">
		//                        <request no=""1""/>
		//                        <request no=""2""/>
		//                        <request no=""3"">
		//                	        <parameter type=""constant"" value=""{depositNumber}"" key=""depositNumber""/>
		//                	        <parameter type=""query"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR' "" key=""currencies""/>
		//                        </request>
		//                        </usecase>
		//                        </usecases>
		//                        </list>";

		//        var responseContent = await MakeDirectCoreServiceCall(body, coreHttpUrl);

		//        var stream = new MemoryStream(Encoding.UTF8.GetBytes(responseContent));
		//        var element = XElement.Load(stream);
		//        var rsCode = element.Descendants().Last(n => n.Name == "rsCode").Value;
		//        var currentAmount = element.Descendants().Single(n => n.Name == "currentAmount").Value;
		//        var currentWithdrawableAmount = element.Descendants().Single(n => n.Name == "currentWithdrawableAmount").Value;

		//        if (rsCode.ToLower() == "de_01")
		//        {
		//            result.IsSuccess = true;
		//            result.Content = new
		//            {
		//                currentAmount,
		//                currentWithdrawableAmount
		//            }.ToJson();
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError(ex, "IsValidAccountNumber error.");
		//        result = (false, string.Empty);
		//    }

		//    return result;
		//}
		//public async Task<string> GetAccountInfo(string depositNumber)
		//{
		//    var mediatorOptions = await GetMediatorServiceOptions();
		//    var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
		//    var corePassword = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
		//    var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
		//    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
		//    var coreHttpUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];
		//    var body = "";
		//    var result="";
		//    try
		//    {
		//         body = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
		//                        <list version=""2"">
		//                            <usecases username=""{username}"" password=""{corePassword}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
		//                                <usecase name=""get-account-info"">
		//                                    <parameter key=""depositNumberOrIBAN"" value=""{depositNumber}"" type=""constant""/>
		//                                </usecase>
		//                            </usecases>
		//                        </list>";

		//        var responseContent = await MakeDirectCoreServiceCall(body, coreHttpUrl);


		//        result = responseContent;

		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError(ex, "GetAccountInfo error.", body);
		//        result = string.Empty;
		//    }
		//    return result;
		//}
		//public async Task<string> MakeDirectCoreServiceCall(string endPointRequestBody, string requestUrl)
		//{
		//    List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("usecaseXML", endPointRequestBody) };
		//    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
		//    HttpRequestMessage httpRequest = new HttpRequestMessage
		//    {
		//        Method = new HttpMethod("POST"),
		//        RequestUri = new Uri(requestUrl)
		//    };

		//    var content = new FormUrlEncodedContent(postData);
		//    httpRequest.Content = content;
		//    var httpClient = _httpClientFactory.CreateHttpClient();
		//    ServicePointManager.Expect100Continue = true;
		//    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		//    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
		//    HttpResponseMessage httpResponse = await httpClient.SendAsync(httpRequest);
		//    var endPointResponse = await httpResponse.Content?.ReadAsStringAsync();
		//    return endPointResponse;
		//}


		//public async Task<string> MakeDirectHttpServiceCall(HttpRequestMessage httpRequest)// string endPointRequestBody, string requestUrl, HttpMethod httpMethod)
		//{
		//    var httpClient = _httpClientFactory.CreateHttpClient();
		//    //var httpRequest = new HttpRequestMessage
		//    //{
		//    //    Method = httpMethod, //new HttpMethod("GET"),
		//    //    RequestUri = new Uri(requestUrl)
		//    //};
		//    //if (httpMethod != HttpMethod.Get)
		//    //    httpRequest.Content = new StringContent(endPointRequestBody);

		//    var httpResponse = await httpClient.SendAsync(httpRequest);
		//    var responseContent =
		//        await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult(string.Empty)).ConfigureAwait(false);
		//    if (httpResponse.StatusCode == HttpStatusCode.OK)
		//    {
		//        return await Task.FromResult(responseContent);
		//    }
		//    return await Task.FromResult("");
		//}
		#endregion

		#region Caching
		public async Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null, bool disableDb = false)
		{
			try
			{
				if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
				{
					if (dispatcherMessage != null)
					{
						if (!disableDb)
							dispatcherMessage.RequestResponse.EsbCacheItemModel.Add(model);
						else
							_logger.LogInformation("CacheInsertToDbIsDisable.");
					}
					_logger.LogInformation("InsertCacheData " + model.CacheKey);
					await _requestCacheService.SetAsync(model.CacheKey, model.EsbCacheItem, model.ExpireTime);
				}
				else
					_logger.LogInformation("Cache is Off");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Insert Cache error " + model.CacheKey + ex.Message);
			}
		}

		public async Task<EsbCacheItem> GetCachedRequest(string cacheKey, bool disableDb = false)
		{
			EsbCacheItem esbCacheItem = null;
			try
			{
				if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
				{
					var cacheStorage = "Not found";

					esbCacheItem = await _requestCacheService.GetAsync<EsbCacheItem>(cacheKey);
					if (esbCacheItem == null)
					{
						if (!disableDb)
						{
							var dateNow = DateTime.Now;
							var requestCache = await _context.RequestCaches.AsNoTracking().Where(s => s.CacheKey == cacheKey && s.ExpireDateTime > dateNow).OrderBy(s => s.Id).LastOrDefaultAsync();
							esbCacheItem = EsbCacheItemModel.SetModel(requestCache);
							if (esbCacheItem != null)
							{
								cacheStorage = "DB";
								TimeSpan timeSpan = requestCache.ExpireDateTime.Subtract(dateNow);
								await _requestCacheService.SetAsync(cacheKey, esbCacheItem, timeSpan);
							}
						}
						else
							_logger.LogTrace("CacheReadFromDbIsDisable.");
					}
					else cacheStorage = "Redis";

					_logger.LogTrace($"GetCachedReq finished. CacheKey: {cacheKey}, Storage: {cacheStorage}");
				}
				else
					_logger.LogTrace("Cache is Off");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Search Cache error. CacheKey: {cacheKey}, Msg: {ex.Message}");
			}
			return esbCacheItem;
		}

		public async Task RemoveRequestCached(string cacheKey)
		{
			try
			{
				if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
				{
					_logger.LogInformation($"RemoveCacheData-CacheKey:{cacheKey}");
					await _requestCacheService.RemoveAsync(cacheKey);
					var requestCache = await _context.RequestCaches.Where(s => s.CacheKey == cacheKey).OrderBy(s => s.Id).LastOrDefaultAsync();
					if (requestCache != null)
					{
						_context.RequestCaches.Remove(requestCache);
						await _context.SaveChangesAsync();
					}
				}
				else
					_logger.LogInformation("Cache is Off");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Remove Cache error {cacheKey}-{ex.Message}");
			}
		}

		public async Task AddRequestCacheSync(List<RequestCache> model)
		{
			try
			{
				if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
				{
					_logger.LogInformation("Insert RequestCache Sync Data.");
					_context.RequestCaches.AddRange(model);
					await _context.SaveChangesAsync();
				}
				else
					_logger.LogInformation("Cache is Off");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Insert RequestCache Sync error " + ex.Message);
			}
		}

		public async Task AddRequestCacheAsync(List<RequestCache> model)
		{
			BaseContext dataContext = null;
			try
			{
				if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
				{
					dataContext = BaseContext.CreateContext(new CurrentUser(), _configuration, null);
					_logger.LogInformation("Insert RequestCache Async Data.");
					dataContext.RequestCaches.AddRange(model);
					await dataContext.SaveChangesAsync();
				}
				else
					_logger.LogInformation("Cache is Off");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Insert RequestCache Async error " + ex.Message);
			}
			finally
			{
				if (dataContext != null)
					dataContext.Dispose();
			}
		}
		#endregion

		#region Other

		public async Task SendingEndpointLogToQueue(DispatcherMessage dispatcherMessage)
		{
			_logger.LogWithState($@"Start add EndpointLogs Q", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			try
			{
				//responseMessage = _dynamicHandler.SessionEndpointLogs.CreateTextMessage(EndPointLogsModel.Create(dispatcherMessage));
				var model = new QueueMessage()
				{
					ClientId = dispatcherMessage.Client.Id,
					CoRelationId = dispatcherMessage.RequestId,
					CreateDateTime = DateTime.Now,
					MessageBody = EndPointLogsModel.Create(dispatcherMessage),
					QueueName = QueueExecutorZoneManager.Get(ActiveMqQueueName.EndpointLogs).QueueName,
					MsgPriority = MsgPriority.Normal,
					RequestId = dispatcherMessage.RequestId,
					TimeOut = new TimeSpan(0, 2, 0),
					//TimeToLive = 
				};
				//responseMessage, ActiveMqQueueName.EndpointLogs, dispatcherMessage.RequestId
				var flagResult = await _dynamicHandler.SendAsync(model, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

				if (!flagResult)
					_logger.LogError($@"Obj add to EndpointLogs Q failed Reqid :{dispatcherMessage.RequestId}");
			}
			catch (Exception ex)
			{
				_logger.LogError($@"Exception when add EndpointLogs to Q Reqid :{dispatcherMessage.RequestId} -- msg:{ex.Message}", ex);
			}
		}

		public bool IsPod(Dictionary<string, string> options, string iban = null, string accountNumber = null, string cardNumber = null)
		{
			try
			{
				if (!string.IsNullOrEmpty(iban))
					return iban.ToLower().Replace("ir", "").Substring(2, 8) == options["PodIbanPattern"];
				else if (!string.IsNullOrEmpty(accountNumber))
					return accountNumber.Split('.')?.Length == 2;
				else if (!string.IsNullOrEmpty(cardNumber))
					return cardNumber.Substring(6, 2) == options["PodProductList"];
				else
				{
					_logger.LogInformation("No check was performed to determine if it was Pod");
					return false;
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, ex.Message);
				return false;
			}
		}

		public async Task<string> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string requestUrl = "", string requestBody = "", int? moduleId = null, string reqUrl = "", bool bypassTrxDate = false)
		{
			var requestTransactionId = string.Empty;
			try
			{
				ResponseMessage responseMessage = null;
				var requestContent = new TransactionSmallInsertOrUpdateModel
				{
					TransactionId = transactionId,
					RequestId = dispatcherMessage.RequestId,
					ClientId = dispatcherMessage.ClientId,
					ModuleApiId = dispatcherMessage.RequestResponse.Module.Id,
					State = state,
					InsertDate = insertDateTime.GetValueOrDefault(DateTime.MinValue),
					ExecutorZone = QueueExecutorZoneManager.Deserialize(SystemSettings.DispatcherOptions.CurrentZone),
					RequestBody = requestBody,
					ModuleId = moduleId,
					RequestUrl = reqUrl,
					RequesterNodeKey = dispatcherMessage.RequestNodeKey,
					RequesterNodeStartDateTime = dispatcherMessage.RequesterNodeStartDateTime,
					BypassTrxDate = bypassTrxDate
				}.ToJson(true);

				if (CheckUseHttpRequestQueue())
				{
					if (SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						_logger.LogInformation("Get TrxId From BTS By Queue");
						var request = new DispatcherMessageHttpReq
						{
							RequestId = dispatcherMessage.RequestId,
							RequestTimeout = TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout),
							BodyBytes = Encoding.UTF8.GetBytes(requestContent),
							HttpMethod = HttpMethodType.Post,
							RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
							ContentType = "application/json",
							EndPointModel = new EndPointModel { EndPointUri = string.IsNullOrEmpty(requestUrl) ? SystemSettings.RequestManagerOptions.BtsTrxGetOrInsertVer01Url : requestUrl },
							ESBConnectionType = ESBConnectionType.PassThrough
						};

						var messageModel = CreateBtsActiveMqMessageModel(dispatcherMessage.RequestId, dispatcherMessage.ClientId.ToSafeString(), request.RequestZone, request.ToJson(true), request.RequestTimeout);
						responseMessage = await SendingHttpRequestToProxySync(messageModel);

						_logger.LogInformation($"Get Result EsbResTime: {responseMessage?.EsbResponseTime} ProxyResT: {responseMessage?.ProxyResponseTime}, Content: {responseMessage?.Content?.ToSafeString()}");
					}
					else
						throw new Exception("Amq is Disable Check AppSetting");
				}
				else
				{
					_logger.LogInformation("Direct Req Get TrxId From BTS ");
					using (var httpRequest = new HttpRequestMessage
					{
						Method = HttpMethod.Post,
						RequestUri = new Uri(string.IsNullOrEmpty(requestUrl) ? SystemSettings.RequestManagerOptions.BtsTrxGetOrInsertVer01Url : requestUrl),
						Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
					})
						responseMessage = await SendRequestAsync(httpRequest, TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout));
					_logger.LogInformation($"Get Result ResT:{responseMessage?.EsbResponseTime}");
				}

				if (responseMessage != null)
				{
					if (responseMessage.IsSuccessStatusCode)
					{
						var btmResponse = responseMessage.Content.JsonDeserialize<BtmResponseModel<TransactionSmallViewModel>>();
						var reusedCount = btmResponse.ResultData.ReusedCount > 0 ? $"-{btmResponse.ResultData.ReusedCount}" : "";
						requestTransactionId = btmResponse.ResultData.TransactionId + reusedCount;
					}
					else
						_logger.LogWarning($@"httpRes StatusCode: {responseMessage.HttpStatusCode} => {(HttpStatusCode)responseMessage.HttpStatusCode} -- httpResponse StatusCode: {responseMessage.IsSuccessStatusCode}-Res: {responseMessage?.Content}");

				}
				else
					_logger.LogWarning("responseMessage null");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "GetRequestTransactionId error" + ex.Message);
			}

			return requestTransactionId;
		}

		public async Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message, string TopicUserName, string TopicPassword, string clientId, bool useSchemaregistry = true)
		{
			await _eventBusHandler.PublishMessage(null, message, TopicName, serverAddress, TopicUserName, TopicPassword, clientId, useSchemaregistry);
			return true;
		}

		public async Task UpdateAsyncRequest(RequestResponseModel requestResponse, string responseBody, int? forcedToState = null)
		{
			var asyncTrackerId = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == SystemSettings.RequestManagerOptions.AsyncRequestTrackerIdHeaderName).Value?.FirstOrDefault();
			if (!string.IsNullOrEmpty(asyncTrackerId))
			{
				var dateTimeNow = DateTime.Now;
				var trx = new Transaction
				{
					TransactionId = asyncTrackerId,
					ClientId = requestResponse.Client.Id,
					TransactionObject = new AsyncRequestUpdateTrxModel
					{
						CompleteDate = dateTimeNow,
						State = 1,
						ResponseBody = responseBody,
						ForceToState = forcedToState
					},
					DataKind = (int)TransactionKind.UpdateAsyncRequest,
					DataKindName = TransactionKind.UpdateAsyncRequest.ToString(),
					CreateDateTime = dateTimeNow,
					RequestId = requestResponse.RequestId
				};

				var qMessage = ActiveMqTrxMessage.Set(trx);
				var sendMessage = ActiveMqSendTrxMessage.Create(qMessage, QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions), 0, MsgPriority.Highest, 0);
				var qSendResult = await SendingTrxToQueue(sendMessage);

				if (qSendResult)
					_logger.LogInformation($"sendToQ Res: {qSendResult} - asyncTrackerId: {asyncTrackerId}");
				else
					_logger.LogWarning($"sendToQ Res: {qSendResult} - asyncTrackerId: {asyncTrackerId}");
			}
		}

		public async Task UpdateAsyncInquiry(RequestResponseModel requestResponse, string responseBody, string requestBody, int? forcedToState = null)
		{
			var asyncTrackerId = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == SystemSettings.RequestManagerOptions.AsyncRequestTrackerIdHeaderName).Value?.FirstOrDefault();
			if (!string.IsNullOrEmpty(asyncTrackerId))
			{
				Transaction trx;
				var dateTimeNow = DateTime.Now;
				if (forcedToState.HasValue)
				{
					trx = new Transaction
					{
						TransactionId = asyncTrackerId,
						ClientId = requestResponse.Client.Id,
						TransactionObject = new AsyncRequestUpdateTrxModel
						{
							CompleteDate = dateTimeNow,
							State = 1,
							ResponseBody = "",
							ForceToState = forcedToState
						},
						DataKind = (int)TransactionKind.UpdateAsyncInquiry,
						DataKindName = TransactionKind.UpdateAsyncInquiry.ToString(),
						CreateDateTime = dateTimeNow,
						RequestId = requestResponse.RequestId
					};
				}
				else
				{
					var providedResponseItems = new List<AsyncInquiryRequestDetailDto>();
					var requestJToken = JToken.Parse(requestBody);
					var responseJToken = JToken.Parse(responseBody);
					if (requestJToken is JArray)
					{
						var responseItems = responseJToken["ResultData"].ToList();

						foreach (var reqToken in requestJToken)
						{
							int inx = JObject.Parse(reqToken.ToString())["RefId"].ToSafeInt();
							providedResponseItems.Add(new AsyncInquiryRequestDetailDto { RefId = inx, Body = responseItems[inx].ToSafeString() });
						}
					}

					trx = new Transaction
					{
						TransactionId = asyncTrackerId,
						ClientId = requestResponse.Client.Id,
						TransactionObject = new AsyncRequestUpdateTrxModel
						{
							CompleteDate = dateTimeNow,
							State = 1,
							ResponseBody = providedResponseItems.ToJson(),
						},
						DataKind = (int)TransactionKind.UpdateAsyncInquiry,
						DataKindName = TransactionKind.UpdateAsyncInquiry.ToString(),
						CreateDateTime = dateTimeNow,
						RequestId = requestResponse.RequestId
					};
				}


				var qMessage = ActiveMqTrxMessage.Set(trx);
				var sendMessage = ActiveMqSendTrxMessage.Create(qMessage, QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions), 0, MsgPriority.Highest, 0);
				var qSendResult = await SendingTrxToQueue(sendMessage);

				if (qSendResult)
					_logger.LogInformation($"sendToQ Res: {qSendResult} - asyncTrackerId: {asyncTrackerId}");
				else
					_logger.LogWarning($"sendToQ Res: {qSendResult} - asyncTrackerId: {asyncTrackerId}");
			}
		}

		public async Task<(bool IsSuccess, string Message, object response)> CallGlobalFunction(string FuncName, params object[] inputs)
		{
			DispatcherMessage dispatcherMessage = new DispatcherMessage() { GlobalFunctionInputParams = inputs, GlobalFunctionMethodName = FuncName };
			await MediatorHandler.CallGlobalFunctionMediator(dispatcherMessage, this);
			return dispatcherMessage.GlobalFunctionResponse;
		}

		public async Task<(bool IsSuccess, string Message, object response)> CallGlobalFunction(string FuncName, DispatcherMessage dispatcherMessage, params object[] inputs)
		{
			dispatcherMessage.GlobalFunctionInputParams = inputs;
			dispatcherMessage.GlobalFunctionMethodName = FuncName;
			await MediatorHandler.CallGlobalFunctionMediator(dispatcherMessage, this);
			return dispatcherMessage.GlobalFunctionResponse;
		}

		#endregion

		#region FTP

		public async Task<FtpResponseModel> ReadFileFromFtp(IFtpRequestModel ftpRequestModel)
		{
			using (var cancellationTokenSource = new CancellationTokenSource())
			{
				var watcher = new Stopwatch();
				try
				{
					var allowMaximumFileLength = int.Parse(SystemSettings.RequestManagerOptions.FtpDownloadAllowMaximumFileLength);
					if (ftpRequestModel.AllowMaximumFileLength != null)
					{
						allowMaximumFileLength = ftpRequestModel.AllowMaximumFileLength.Value;
					}

					var bufferSize = int.Parse(SystemSettings.RequestManagerOptions.FtpDownloadBufferSize);
					if (ftpRequestModel.BufferSize != null)
					{
						bufferSize = ftpRequestModel.BufferSize.Value;
					}

					var fromByte = 0;
					if (ftpRequestModel.FromByte != null)
					{
						fromByte = ftpRequestModel.FromByte.Value;
					}

					ftpRequestModel.Method = WebRequestMethods.Ftp.DownloadFile;
					var ftpWebRequest = _ftpWebRequestFactory.Create(ftpRequestModel);
					_logger.LogInformation($@"Start ReadFileFromFtp -- path: {ftpWebRequest.RequestUri.GetLeftPart(UriPartial.Authority)} -- TimeOut: {ftpRequestModel.ReadWriteTimeout.GetValueOrDefault(_ftpConnectionOptions.ReadWriteTimeout)}");

					cancellationTokenSource.CancelAfter(TimeSpan.FromMilliseconds(ftpRequestModel.ReadWriteTimeout.GetValueOrDefault(_ftpConnectionOptions.ReadWriteTimeout)));

					var destinationArray = new byte[bufferSize];

					var webResponse = await ftpWebRequest.GetResponseAsync();

					using (var stream = webResponse.GetResponseStream())
					{
						cancellationTokenSource.Cancel();
						watcher.Stop();

						using (var memorystream = new MemoryStream())
						{
							stream.CopyTo(memorystream);
							stream.Close();
							memorystream.Position = fromByte;

							byte[] buffer = new byte[bufferSize];
							if (memorystream.Read(buffer, 0, bufferSize) > 0)
							{
								destinationArray = buffer;
							}
							memorystream.Close();
						}
					}
					_logger.LogInformation($@"Send ""{bufferSize}"" bytes of file.");
					return new FtpResponseModel
					{
						BodyBytes = destinationArray,
						IsMultipart = false
					};
				}
				catch (TaskCanceledException taskCanceledException)
				{
					watcher.Stop();
					_logger.LogWarning(taskCanceledException, $@"ReadFileFromFtp TaskCanceledException ResTime: {watcher.ElapsedMilliseconds}ms -- {taskCanceledException.Message}");
					throw;
				}
				catch (Exception exception)
				{
					watcher.Stop();
					_logger.LogError(exception, $@"ReadFileFromFtp Exception ResTime: {watcher.ElapsedMilliseconds}ms -- {exception.Message}");
					throw;
				}
			}
		}

		public async Task<long> GetFileSizeFromFtp(FtpRequestModel request)
		{
			long fileSize;
			request.Method = WebRequestMethods.Ftp.GetFileSize;
			var ftpWebRequest = _ftpWebRequestFactory.Create(request);
			try
			{
				var ftpWebResponse = (FtpWebResponse)await ftpWebRequest.GetResponseAsync();
				fileSize = ftpWebResponse.ContentLength;
				ftpWebResponse.Close();
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, $@"GetFileSizeFromFtp Exception Message: {exception.Message}");
				throw;
			}
			return fileSize;
		}

		public async Task SaveTransactionsToDataBase(string batchTransaction, string transactionId,
			string requestId, string kinds, string executerZone, string correlationId)
		{
			try
			{
				_context.TransactionsFailedToProcessOverQueues.Add(new TransactionsFailedToProcessOverQueue
				{
					ExecuterZone = executerZone,
					InsertDate = DateTime.Now,
					RequestId = requestId,
					TransactionId = transactionId,
					BatchTransaction = batchTransaction,
					TransactionKinds = kinds,
					CorrelationId = correlationId
				});
				await _context.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Can not save BatchTransaction to db - {batchTransaction}");
			}
		}

		#endregion

		public async Task<IQueueResponseModel> DirectDbCall(DbRequestModel dbRequest, int clientId, string requestId, string queueName, bool syncCall = true)
		{
			IQueueResponseModel response = null;

			try
			{
				if (!SystemSettings.QueueConfiguration.IsQueueEnable)
					throw new Exception("AMQ is Disable Check AppSetting");

				var timeout = TimeSpan.FromSeconds(dbRequest.TimeOut.GetValueOrDefault());
				var queueMessage = new ActiveMqProxyMessage
				{
					MessageBody = dbRequest.ToJson(true),
					DataKind = (int)ProxyReqKind.DbRequest,
					DataKindName = ProxyReqKind.DbRequest.ToString(),
					ClientId = clientId,
					RequestId = requestId
				};

				var queueSendModel = ActiveMqSendProxyMessage.Create(queueMessage, QueueExecutorZoneManager.Deserialize(queueName), timeout, timeout.Add(TimeSpan.FromMilliseconds(SystemSettings.QueueConfiguration.SenderCareTime))); ;

				if (syncCall)
					response = await SendingRequestToProxySync(queueSendModel);
				else
					response = await SendingRequestToProxyAsync(queueSendModel);

				_logger.LogInformation($"Get Result EsbResTime:{response?.EsbResponseTime} ProxyResT:{response?.ProxyResponseTime} Res:{response?.IsSuccess ?? false}");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}

			return response;
		}

		private bool CheckUseHttpRequestQueue()
		{
			if (SystemSettings.RequestManagerOptions.UseHttpRequestQueue == EsbRequestPattern.ProxyCall
				|| SystemSettings.RequestManagerOptions.UseHttpRequestQueue == EsbRequestPattern.DynamicCall)
				return true;
			else
				return false;
		}
	}
}
