using Apache.NMS;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Business.Helper;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.RequestHandlers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Models;
using System.Diagnostics;
using System.Net;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.MessageQueue
{
    public class Dispatcher : IDispatcher
	{
		#region Fields 
		private readonly ILogger _logger;
		private readonly IRequestManager _requestManager;
		//private readonly IMediatorHandler _mediatorHandler;
		private readonly LogOptions _logOptions;
		private readonly IRedirectRequestHelperFactory _redirectRequestHelperFactory;
		//private readonly IRequestBuilderFactory _requestBuilderFactory;
		private readonly ICryptographyService _cryptographyService;
		private readonly SelfCallEsbHandler _selfCallEsbHandler;
		private string _mediatorName;
		private readonly IRequestHandler _requestHandler;
		private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;
		private readonly IBackendCacheService _cacheService;
		private readonly IConfiguration _configuration;
		#endregion

		#region Constructor 
		public Dispatcher(
			ILogger<Dispatcher> logger,
			IRequestManager requestManager,
			//IMediatorHandler mediatorHandler,
			LogOptions logOptions,
			IRedirectRequestHelperFactory redirectRequestHelperFactory,
			//IRequestBuilderFactory reuRequestBuilderFactory,
			ICryptographyService cryptographyService,
			SelfCallEsbHandler selfCallEsbHandler,
			IRequestHandler requestHandler,
			TransactionStorageTemporaryManager transactionStorageTemporaryManager,
			IBackendCacheService cacheService,
			IConfiguration configuration
			)
		{
			_logger = logger;
			_requestManager = requestManager;
			//_mediatorHandler = mediatorHandler;
			_logOptions = logOptions;
			_logOptions.NoLogItems = _logOptions.NoLogItems ?? new List<string>();
			_redirectRequestHelperFactory = redirectRequestHelperFactory;
			//_requestBuilderFactory = reuRequestBuilderFactory;
			_cryptographyService = cryptographyService;
			_selfCallEsbHandler = selfCallEsbHandler;
			_requestHandler = requestHandler;
			this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
			_cacheService = cacheService;
			_configuration = configuration;
		}
		#endregion
		private async Task DoInlineOperation(DispatcherMessage dispatcherMessage, ApiStepOperationKind apiStepOperationKind, Activity activity = null)
		{
			List<ModuleApiStepModel> moduleApiStepModels = new List<ModuleApiStepModel>();
			switch (apiStepOperationKind)
			{
				case ApiStepOperationKind.PreInflowOperation:
					moduleApiStepModels = dispatcherMessage.PreInflowOperations;

					break;
				case ApiStepOperationKind.PostInflowOperation:
					moduleApiStepModels = dispatcherMessage.PostInflowOperations;

					break;
				case ApiStepOperationKind.PreOutflowOperation:
					moduleApiStepModels = dispatcherMessage.PreOutflowOperations;

					break;
				case ApiStepOperationKind.PostOutflowOperation:
					moduleApiStepModels = dispatcherMessage.PostOutflowOperations;

					break;
				default:
					break;
			}

			if (moduleApiStepModels.AnyNotNull())
			{
				using var _ = ObservabilityHelper.AddToTrace(activity?.Context, apiStepOperationKind.ToString(), ActivityKind.Internal);
				dispatcherMessage.BackUpSteps().ClearSteps().InitSteps(moduleApiStepModels, innerOperationStepKindName: apiStepOperationKind.ToString());
				await SendRequestToEndpointAsync(dispatcherMessage);
				dispatcherMessage.ClearSteps(clearRecordedSteps: false, clearInnerOperationRecordedSteps: true).RestoreSteps();
			}
		}

		public async Task<ResponseMessage> SendRequestToEndpointAsync(DispatcherMessage dispatcherMessage)
		{
			var redirectRequestHelper = _redirectRequestHelperFactory.GetHandler(dispatcherMessage.ESBConnectionType, dispatcherMessage.ModuleType);
			var responseMessage = new ResponseMessage();
			dispatcherMessage.LogOptions = _logOptions;
			string proxyIP = string.Empty;
			string proxyEndPointUrl = string.Empty;

			using var moduleApiStepsParentActivity = ObservabilityHelper.AddToTrace("CallMediators", ActivityKind.Internal);

			_logger.IncomingHttpRequestBody(dispatcherMessage);

			_logger.ManageDispatcherInfo($"Mediator Namespaces Count: {dispatcherMessage.MediatorNamespaces.Count}." , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			if (dispatcherMessage.MediatorNamespaces.Count != 0)
			{
				try
				{
					while (dispatcherMessage.MediatorIndex < dispatcherMessage.MediatorNamespaces.Count)
					{
						_mediatorName = dispatcherMessage.GetMediatorName();

						using var mediatorActivity = ObservabilityHelper.AddToTrace((moduleApiStepsParentActivity?.Context).GetValueOrDefault(), $"{_mediatorName}", ActivityKind.Internal);
						mediatorActivity.SetActivityTag("mediatorName", _mediatorName);
						mediatorActivity.SetActivityTag("mediatorIndex", dispatcherMessage.MediatorIndex);

						if (!IsValidAccessClient(dispatcherMessage))
						{
							dispatcherMessage.MediatorIndex++;
							continue;
						}

						CalcHeader(dispatcherMessage);
						if (dispatcherMessage.IsSameSession)
						{
							var sameSessionRes = await ExecAsSameSession(dispatcherMessage, responseMessage);
							if (sameSessionRes == SameSessionResponseType.Break)
								break;

							continue;
						}

						dispatcherMessage.ClearInMediatorSteps();
						responseMessage.EsbResponseTime = 0;
						responseMessage.ProxyResponseTime = 0;
						var tempIndex = dispatcherMessage.MediatorIndex;
						dispatcherMessage.SetSendAckConfigBasedOnApiAndStep();

						//Start config recording steps datas 
						if (dispatcherMessage.HasStepAnyRecordingOperationData(tempIndex))
							dispatcherMessage.GenerateCurrentRecordStepCacheKey(tempIndex);

						var timeDiff = DateTime.Now.Subtract(dispatcherMessage.StartTime);

						if (timeDiff > dispatcherMessage.TotalApiProgressTimeOut)
							throw ServiceBusClientException.HttpResponseMessageTimeOut();

						_logger.ManageDispatcherInfo($"{_mediatorName} Proc Start MediatorIndex: {dispatcherMessage.MediatorIndex}.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

						dispatcherMessage.GetIrreversible();
						dispatcherMessage.SetEndPoint();

						await DoInlineOperation(dispatcherMessage, ApiStepOperationKind.PreInflowOperation, mediatorActivity);

						using var inflowActivity = ObservabilityHelper.AddToTrace((mediatorActivity?.Context).GetValueOrDefault(), "InflowOperation", ActivityKind.Internal);
						await _requestManager.MediatorHandler.CallInFlowMediator(dispatcherMessage, _requestManager);
						dispatcherMessage.KeepStepData(ApiStepOperationKind.InFlow, tempIndex);

						inflowActivity.StopActivity();

						await DoInlineOperation(dispatcherMessage, ApiStepOperationKind.PostInflowOperation, mediatorActivity);

						dispatcherMessage.CalcExtraInfo();

						mediatorActivity.SetActivityTag("flowState", dispatcherMessage.FlowState);

						if (tempIndex != dispatcherMessage.MediatorIndex)
						{
							mediatorActivity.SetActivityTag("mediatorIndexChanged", true);
							_logger.ManageDispatcherInfo($"{_mediatorName} MediatorIndex changed.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
							continue;
						}

						if ((!dispatcherMessage.FlowState || dispatcherMessage.IsPreMediationStep) && !string.IsNullOrWhiteSpace(dispatcherMessage.CallBackMediator))
						{
							dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Select(a => a.ToUpper()).ToList().IndexOf(dispatcherMessage.CallBackMediator);
							_logger.ManageDispatcherInfo($"{_mediatorName} MediatorIndex changed to callback {dispatcherMessage.CallBackMediator}.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
							dispatcherMessage.CallBackMediator = null;
							continue;
						}
						if (!dispatcherMessage.FlowState)
						{
							responseMessage = new ResponseMessage
							{
								HttpStatusCode = (int)dispatcherMessage.StatusCode,
								IsSuccessStatusCode = dispatcherMessage.IsSuccessStatusCode
							};
							_logger.ManageDispatcherInfo($"FlowState Set False Break Loop after inflow.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
							break;
						}
						if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse) && !dispatcherMessage.IsPreMediationStep)
						{
							if (SystemSettings.RequestManagerOptions.TestModeEnable)
							{
								await DoInlineOperation(dispatcherMessage, ApiStepOperationKind.PreOutflowOperation, mediatorActivity);

								await _requestManager.MediatorHandler.CallOutFlowMediator(dispatcherMessage, _requestManager);
								dispatcherMessage.KeepStepData(ApiStepOperationKind.OutFlow, tempIndex);

								await DoInlineOperation(dispatcherMessage, ApiStepOperationKind.PostOutflowOperation, mediatorActivity);
								dispatcherMessage.MediatorIndex++;
								continue;
							}

							await ExecuteRequestAsync(dispatcherMessage, responseMessage, redirectRequestHelper);
							dispatcherMessage.KeepStepData(ApiStepOperationKind.EndPoint, tempIndex);

							await DoInlineOperation(dispatcherMessage, ApiStepOperationKind.PreOutflowOperation, mediatorActivity);

							using var outflowStepActivity = ObservabilityHelper.AddToTrace((mediatorActivity?.Context).GetValueOrDefault(), $"OutflowOperation", ActivityKind.Internal);
							await _requestManager.MediatorHandler.CallOutFlowMediator(dispatcherMessage, _requestManager);
							dispatcherMessage.KeepStepData(ApiStepOperationKind.OutFlow, tempIndex);

							outflowStepActivity.StopActivity();

							await DoInlineOperation(dispatcherMessage, ApiStepOperationKind.PostOutflowOperation, mediatorActivity);

							if (!dispatcherMessage.FlowState)
							{
								_logger.ManageDispatcherInfo($"FlowState Set False Break Loop.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
								break;
							}
						}
						else if (dispatcherMessage.IsPreMediationStep)
						{
							_logger.ManageDispatcherInfo("PreMedStep Enable.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						}
						else
						{
							responseMessage = new ResponseMessage
							{
								HttpStatusCode = (int)dispatcherMessage.StatusCode,
								IsSuccessStatusCode = dispatcherMessage.IsSuccessStatusCode
							};
							break;
						}

						if (!string.IsNullOrWhiteSpace(dispatcherMessage.CallBackMediator) && dispatcherMessage.MediatorIndex == tempIndex)
						{
							dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces
								.Select(a => a.ToUpper())
								.ToList()
								.IndexOf(dispatcherMessage.CallBackMediator);

							_logger.ManageDispatcherInfo($"{_mediatorName} MediatorIndex changed to callback {dispatcherMessage.CallBackMediator}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
							dispatcherMessage.CallBackMediator = null;
						}

						if (tempIndex == dispatcherMessage.MediatorIndex && !dispatcherMessage.RepeatMediatorStep)
							dispatcherMessage.MediatorIndex++;

						if (dispatcherMessage.RepeatMediatorStep)
							dispatcherMessage.RepeatMediatorStep = false;
						proxyIP = dispatcherMessage?.ResponseMessages?.LastOrDefault()?.ProxyIP;
						proxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri;

					}
					responseMessage.ContentType = dispatcherMessage?.ContentType;
					responseMessage.Headers = dispatcherMessage?.ResponseHeaders;
					responseMessage.Cookies = dispatcherMessage?.ResponseCookies;
					responseMessage.HttpStatusCode = (int)dispatcherMessage?.StatusCode;
					responseMessage.IsSuccessStatusCode = dispatcherMessage.IsSuccessStatusCode;

				}
				catch (Exception ex)
				{
					moduleApiStepsParentActivity.AddActivityException(ex);
					if (!(ex is MediatorException) && !(ex is ServiceBusClientException) && !(ex is ServiceBusServerException))
						_logger.ManageDispatcherException($"Loop Exc: {ex.Message}", ex);

					dispatcherMessage.FlowState = false;

					//For group service
					if ((!string.IsNullOrEmpty(dispatcherMessage.TransactionId) || dispatcherMessage.Transactions.Any()) && SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						Message message;
						switch (ex)
						{
							case MediatorException model:
								{
									message = await _requestManager.GetResultMessageByRsCode(model.RsCode);

									if (dispatcherMessage.Transactions.Any() && dispatcherMessage.Transactions.Last().RsCode == 0)
									{
										_logger.ManageDispatcherWarning($"Trx RsCode changed to {model.RsCode}.");
										dispatcherMessage.Transactions.Last().RsCode = model.RsCode;
									}
									break;
								}
							default:
								{
									message = await _requestManager.GetResultMessageByRsCode(dispatcherMessage.StatusCode != HttpStatusCode.RequestTimeout ? 0 : 804);
									break;
								}
						}
						dispatcherMessage.RequestResponse.OutComingHttpResponseBody = new { Message = message.FaMessage, message.RsCode, IsSuccess = false }.ToJson();
					}
					ex.Data.Add("EsbResponseTimes", dispatcherMessage.RequestResponse.EsbResponseTimes);
					ex.Data.Add("ProxyResponseTimes", dispatcherMessage.RequestResponse.ProxyResponseTimes);
					ex.Data.Add("HttpStatusCode", (int)dispatcherMessage.StatusCode);
					throw;
				}
			}
			else
			{
				using var mediatorActivity = ObservabilityHelper.AddToTrace((moduleApiStepsParentActivity?.Context).GetValueOrDefault(), "HttpReq Direct without Mediator", ActivityKind.Internal);

				dispatcherMessage.CalcExtraInfo();
				CalcHeader(dispatcherMessage);
				_logger.ManageDispatcherInfo("HttpReq Direct without Mediator.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
				dispatcherMessage.SetEndPoint();
				dispatcherMessage.SetSendAckConfigBasedOnApi();

				_logger.HttpRequestUrlWithoutMediator(dispatcherMessage);
				_logger.ManageDispatcherInfo(dispatcherMessage.RequestHeaders, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

				if (SystemSettings.RequestManagerOptions.UseHttpRequestQueue == EsbRequestPattern.DynamicCall
					|| SystemSettings.RequestManagerOptions.UseHttpRequestQueue == EsbRequestPattern.ProxyCall)
				{
					if (SystemSettings.QueueConfiguration.IsQueueEnable)
					{
						responseMessage = await _requestManager.SendingHttpRequestToProxySync(CreateActiveMqSendProxyMessage(dispatcherMessage));
						dispatcherMessage.RequestResponse.ProxyResponseTimes += responseMessage?.ProxyResponseTime;
					}
					else
						_logger.LogWarning("AMQ is Disable Check AppSetting");
				}
				else
				{
					responseMessage = await SendRequestDircetCall(dispatcherMessage, responseMessage);
				}

				dispatcherMessage.RequestResponse.EsbResponseTimes += responseMessage?.EsbResponseTime;

				if (responseMessage == null)
				{
					_logger.ManageDispatcherException($"HttpRes Null.");
					throw ServiceBusServerException.ErrorInHttpResponseMessage(HttpStatusCode.InternalServerError);
				}

				_logger.HttpResponseHeaders(responseMessage, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

				dispatcherMessage.RequestResponse.Module.RequestModuleApi.CircuitBreakerProtectionSteratey.
					CheckResult(new SummaryResponseMessageForCB
					{
						IsSuccessStatusCode = responseMessage.IsSuccessStatusCode,
						HttpStatusCode = responseMessage.HttpStatusCode,
						Content = responseMessage.Content,
						ReqId = dispatcherMessage.RequestId,
                        EndpointUri = dispatcherMessage.EndPointModel?.EndPointUri
                    });

				if ((int)HttpStatusCode.RequestTimeout == responseMessage.HttpStatusCode)
				{
					_logger.ManageDispatcherException($"HttpRes Message: {responseMessage.HttpStatusCode.ToString()} => {((HttpStatusCode)responseMessage.HttpStatusCode).ToString()}");
					throw ServiceBusClientException.HttpResponseMessageTimeOut();
				}
				if (!responseMessage.IsSuccessStatusCode && string.IsNullOrWhiteSpace(responseMessage.Content))
				{
					_logger.ManageDispatcherException($"HttpRes Msg: {responseMessage.HttpStatusCode.ToString()} No content Res.");
					throw ServiceBusServerException.ErrorInHttpResponseMessage((HttpStatusCode)responseMessage.HttpStatusCode);
				}
				proxyIP = dispatcherMessage?.ResponseMessages?.LastOrDefault()?.ProxyIP;
				proxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri;
				dispatcherMessage.EndPointResponse = responseMessage?.Content;
			}

			responseMessage.RequestUrl = dispatcherMessage.EndPointModel.EndPointUri?.Trim('/');

			responseMessage.ContentType = dispatcherMessage.ESBConnectionType == ESBConnectionType.PassThrough ? dispatcherMessage.ContentType : "application/json";
			responseMessage.RequestId = dispatcherMessage.Id;
			var listClassNames = dispatcherMessage.SoapModuleApiReplaceItems?.Select(i => i.ReplaceName).Distinct().ToList();
			responseMessage.Content = redirectRequestHelper.GetResponse(dispatcherMessage.EndPointResponse, dispatcherMessage.SoapOutputTag, listClassNames);



			responseMessage.ProxyIP = proxyIP;
			responseMessage.ProxyEndPointUrl = proxyEndPointUrl;

			_logger.ManageDispatcherInfo($@"Final Res: {responseMessage.HttpStatusCode}, {responseMessage.IsSuccessStatusCode}, {responseMessage.ContentType}",
				dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			_logger.OutcomingHttpRequestBody(dispatcherMessage);

			dispatcherMessage.RequestResponse.EsbResponseTimes = dispatcherMessage.RequestResponse.EsbResponseTimes?.TrimEnd(',');
			dispatcherMessage.RequestResponse.ProxyResponseTimes = dispatcherMessage.RequestResponse.ProxyResponseTimes?.TrimEnd(',');

			return responseMessage;
		}

		public async Task RecordApiStepData(string requestId,
			List<(string, string)> moduleApiStepsData,
			JsonSerializerSettings jsonSerializerSettings,
			string dataBaseName)
		{
			if (!ShouldProcessData(moduleApiStepsData, dataBaseName))
				return;

			var key = CacheKeys.RecordModuleApiStepData(requestId);
			var ttl = GetTimeToLive();

			if (ttl == TimeSpan.Zero)
			{
				LogMissingTtlConfiguration();
				return;
			}

			try
			{
				await StoreDataBasedOnDestination(dataBaseName, key, moduleApiStepsData, jsonSerializerSettings, ttl);
			}
			catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
			{
				LogTtlConfigurationError(ex);
			}
			catch (Exception ex)
			{
				LogStorageError(requestId, dataBaseName, ex);
			}
		}

		#region RequestExec

		private async Task ExecuteRequestAsync(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage, IRedirectRequestHelper redirectRequestHelper)
		{
			using var executeRequestActivity = ObservabilityHelper.AddToTrace("SendRequestToEndpoint", ActivityKind.Internal);

			var steps = dispatcherMessage.RequestResponse.Module.RequestModuleApi?.ModuleApiSteps?.Any();
			var currentStep = steps.GetValueOrDefault(false) ? dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex] : null;

			bool isStepQueueKind = false;

			if (currentStep.EndPoint?.CommunicationType == CommunicationType.Queue &&
				!string.IsNullOrEmpty(dispatcherMessage.X_Www_Form_Urlencoded_Content) &&
				!string.IsNullOrEmpty(currentStep.RequestQueue) &&
				!string.IsNullOrEmpty(currentStep.ResponseQueue))
			{
				isStepQueueKind = true;

				ConvertToQueueRequest(dispatcherMessage, currentStep);
			}

			dispatcherMessage.CalcRequestMode();

			if (SystemSettings.DispatcherOptions.AllowMock && dispatcherMessage.UseSimulator())
			{
				if (!dispatcherMessage.RequestHeaders.ContainsKey("ESBRequestGUID"))
					dispatcherMessage.RequestHeaders.Add("ESBRequestGUID", new string[] { dispatcherMessage.RequestId });
				else
					dispatcherMessage.RequestHeaders["ESBRequestGUID"] = new string[] { dispatcherMessage.RequestId };

				if (!dispatcherMessage.RequestHeaders.ContainsKey("ApiKey"))
					dispatcherMessage.RequestHeaders.Add("ApiKey", new string[] { SystemSettings.DispatcherOptions.ESBApiKey });
				else
					dispatcherMessage.RequestHeaders["ApiKey"] = new string[] { SystemSettings.DispatcherOptions.ESBApiKey };

				if (!dispatcherMessage.RequestHeaders.ContainsKey("host"))
					dispatcherMessage.RequestHeaders.Add("host", new string[] { new Uri(SystemSettings.DispatcherOptions.SimulatorUrl).Authority });
				else
					dispatcherMessage.RequestHeaders["host"] = new string[] { new Uri(SystemSettings.DispatcherOptions.SimulatorUrl).Authority };

				dispatcherMessage.EndPointModel.EndPointUri = SystemSettings.DispatcherOptions.SimulatorUrl + new Uri(dispatcherMessage.EndPointModel.EndPointUri).PathAndQuery;
			}

			executeRequestActivity.SetActivityTag("MediatorStepKind", currentStep?.MediatorStepKind);

			if (currentStep?.MediatorStepKind == MediatorStepKind.SelfCallEsb)
				responseMessage = await _selfCallEsbHandler.Call(dispatcherMessage, currentStep);
			else
			{
				executeRequestActivity.SetActivityTag("UseHttpRequestQueue", SystemSettings.RequestManagerOptions.UseHttpRequestQueue);
				executeRequestActivity.SetActivityTag("CurrentZone", SystemSettings.DispatcherOptions.CurrentZone);
				executeRequestActivity.SetActivityTag("MediatorZone", dispatcherMessage.GetMediatorZone().QueueName);
				executeRequestActivity.SetActivityTag("RequestMode", dispatcherMessage.RequestMode);
				executeRequestActivity.SetActivityTag("IsSyncRequest", dispatcherMessage.IsSyncQueueRequest);
				executeRequestActivity.SetActivityTag("MediadtorEndPoint", dispatcherMessage.MediadtorEndPoints[dispatcherMessage.MediatorIndex]);

				switch (SystemSettings.RequestManagerOptions.UseHttpRequestQueue)
				{
					case EsbRequestPattern.DynamicCall:
						if (dispatcherMessage.CheckStepUseHttpRequestQueue())
							responseMessage = await SendRequestProxyCall(dispatcherMessage, responseMessage);
						else
						{
							if (SystemSettings.DispatcherOptions.CurrentZone.ToUpper() != dispatcherMessage.GetMediatorZone().QueueName.ToUpper())
								responseMessage = await SendRequestProxyCall(dispatcherMessage, responseMessage);
							else if (SystemSettings.DispatcherOptions.CurrentZone.ToUpper() == dispatcherMessage.GetMediatorZone().QueueName.ToUpper())
								responseMessage = await SendRequestDircetCall(dispatcherMessage, responseMessage);
						}
						break;
					case EsbRequestPattern.ProxyCall:
						responseMessage = await SendRequestProxyCall(dispatcherMessage, responseMessage);
						break;
					case EsbRequestPattern.DirectCall:
						responseMessage = await SendRequestDircetCall(dispatcherMessage, responseMessage);
						break;
				}
			}

			if (responseMessage == null)
			{
				_logger.ManageDispatcherException($"HttpRes Null.");
				throw ServiceBusServerException.ErrorInHttpResponseMessage(HttpStatusCode.InternalServerError);
			}
			if (isStepQueueKind)
			{
				responseMessage.Content = CoreQueueResponselModel.ExtractResult(responseMessage.Content);
			}

			_logger.HttpResponseHeaders(responseMessage, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			dispatcherMessage.RequestResponse.Module.RequestModuleApi.CircuitBreakerProtectionSteratey.
				CheckResult(new SummaryResponseMessageForCB
				{
					IsSuccessStatusCode = responseMessage.IsSuccessStatusCode,
					HttpStatusCode = responseMessage.HttpStatusCode,
					Content = responseMessage.Content,
                    ReqId = dispatcherMessage.RequestId,
                    EndpointUri = dispatcherMessage.EndPointModel?.EndPointUri
                }, dispatcherMessage.GetMediatorName());
			CalculateResponseMessage(dispatcherMessage, responseMessage);

		}

		private static void ConvertToQueueRequest(DispatcherMessage dispatcherMessage, ModuleApiStepModel currentStep)
		{
            string connectionName = currentStep.EndPoint?.UpdateAt is DateTime updateAt
									? $"{currentStep.RequestQueue}-{currentStep.ResponseQueue}-{updateAt:yyyy-MM-dd-HH-mm}"
									: $"{currentStep.RequestQueue}-{currentStep.ResponseQueue}";

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
							requestId: dispatcherMessage.RequestId,
							connectionName: connectionName,
							connectionUriString: currentStep.EndPoint.Address,
							content: new
							{
								requestId = dispatcherMessage.RequestId,
								usecaseXML = dispatcherMessage.X_Www_Form_Urlencoded_Content,
								showExceptions = "true",
								accessToken = (dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out var values) && values.Length > 0) ?
								dispatcherMessage.RequestHeaders["accessToken"]?.FirstOrDefault().ToString() : null,
								sameSession = "false"
							}.ToJson(),
							writeQueue: currentStep.RequestQueue,
							readQueue: currentStep.ResponseQueue,
							isAsync: currentStep.StepRunningKind == StepRunningKind.Async ? true : false,
							requestTimeout: dispatcherMessage.GetRequestTimeout(),
							readWriteMode: QueueRequestReadWrite.TextMessage,
							acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
							sendNmsReplyTo: true,
							username : currentStep.EndPoint!.QueueUsername! , 
							password : currentStep.EndPoint!.QueuePassword! 
							);

			dispatcherMessage.X_Www_Form_Urlencoded_Content = null;
		}

		private async Task<ResponseMessage> SendRequestProxyCall(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage)
		{
			_logger.ManageDispatcherInfo("Start Sending ProxyCall Request.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			switch (dispatcherMessage.RequestMode)
			{
				case ProxyReqKind.QueueRequest:
				case ProxyReqKind.HttpRequest:
					{
						CheckActiveMqIsEnabled();

						var queueSendModel = CreateActiveMqSendProxyMessage(dispatcherMessage);
						if (dispatcherMessage.IsSyncQueueRequest)
							responseMessage = await _requestManager.SendingHttpRequestToProxySync(queueSendModel);
						else
							responseMessage = await _requestManager.SendingHttpRequestToProxyAsync(queueSendModel);

						dispatcherMessage.RequestResponse.ProxyResponseTimes += responseMessage?.ProxyResponseTime + ",";
						break;
					}
				case ProxyReqKind.DbRequest:
				case ProxyReqKind.FtpRequest:
				case ProxyReqKind.MailRequest:
				case ProxyReqKind.SftpRequest:
				case ProxyReqKind.KafkaRequest:
					{
						CheckActiveMqIsEnabled();
						var queueSendModel = CreateActiveMqSendProxyMessage(dispatcherMessage);
						IQueueResponseModel response;
						if (dispatcherMessage.IsSyncQueueRequest)
							response = await _requestManager.SendingRequestToProxySync(queueSendModel);
						else
							response = await _requestManager.SendingRequestToProxyAsync(queueSendModel);

						dispatcherMessage.RequestResponse.ProxyResponseTimes += response?.ProxyResponseTime + ",";

						responseMessage = ResponseMessage.Create(response);
						responseMessage.EsbResponseTime = response.EsbResponseTime;
						break;
					}
			}

			_logger.ManageDispatcherInfo("End Sending ProxyCall Request.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			return responseMessage;
		}
		private async Task<ResponseMessage> SendRequestDircetCall(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage)
		{
			_logger.ManageDispatcherInfo("Start Sending DircetCall Request.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			if (dispatcherMessage.RequestMode == ProxyReqKind.HttpRequest || dispatcherMessage.RequestMode == ProxyReqKind.QueueRequest)
				_logger.HttpRequestUrl(dispatcherMessage);


			CryptographyAlgorithmType? cryptographyAlgorithmType = null;

			if (dispatcherMessage.ModuleApiSteps != null && dispatcherMessage.ModuleApiSteps.Any())
				if (dispatcherMessage.ModuleApiSteps[dispatcherMessage.MediatorIndex].CryptographyAlgorithm != null)
					cryptographyAlgorithmType = dispatcherMessage.ModuleApiSteps[dispatcherMessage.MediatorIndex].CryptographyAlgorithm;

			if (dispatcherMessage.RequestMode == ProxyReqKind.QueueRequest && SystemSettings.DispatcherOptions.AllowMock && dispatcherMessage.UseSimulator())
			{
				dispatcherMessage.QueueRequest.ConnectionUriString = SystemSettings.QueueConfiguration.SimulatorConnectionUri;
				_logger.LogWithState($"SimulatorUri:{dispatcherMessage.QueueRequest.ConnectionUriString}" , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
				var req = new QueueRequestMessageModel
				{
					Body = dispatcherMessage.QueueRequest.ReadWriteMode == QueueRequestReadWrite.ByteMessage ? dispatcherMessage.QueueRequest.ByteContent.ConvertToString() : dispatcherMessage.QueueRequest.TextContent,
					Route = dispatcherMessage.GetMediatorName(),
					CoRelationId = dispatcherMessage.RequestId,
					Headers = new Dictionary<string, string>()
								{
									{"ApiKey", SystemSettings.DispatcherOptions.ESBApiKey },
									{"ESBRequestGUID", dispatcherMessage.RequestId }
								}
				};

				if (cryptographyAlgorithmType != null && dispatcherMessage.QueueRequest != null)
				{
					var encode = _cryptographyService.EncodeMessage(dispatcherMessage.QueueRequest.Content, cryptographyAlgorithmType);
					req.Body = Cryptography.ByteArrayToHexString(encode);
				}

				dispatcherMessage.QueueRequest.TextContent = req.ToJson();
				dispatcherMessage.QueueRequest.ReadWriteMode = QueueRequestReadWrite.TextMessage;
				dispatcherMessage.QueueRequest.WriteQueue = "Simulator-Request";
				dispatcherMessage.QueueRequest.ReadQueue = "Simulator-Response";
				dispatcherMessage.QueueRequest.ConnectionName = "Simulator";
			}
			else if (cryptographyAlgorithmType != null && dispatcherMessage.QueueRequest != null)
			{
				var encode = _cryptographyService.EncodeMessage(dispatcherMessage.QueueRequest.Content, cryptographyAlgorithmType);
				var hexString = Cryptography.ByteArrayToHexString(encode);
				dispatcherMessage.QueueRequest.Content = hexString;
				dispatcherMessage.QueueRequest.TextContent = hexString;
			}

			_logger.ManageDispatcherInfo(dispatcherMessage.RequestHeaders, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			responseMessage = await _requestHandler.ProcessRequest(ExternalRequestModel.SetFromESB(dispatcherMessage, dispatcherMessage.RequestMode));
			dispatcherMessage.RequestResponse.ProxyResponseTimes += responseMessage?.ProxyResponseTime + ",";

			_logger.ManageDispatcherInfo("End Sending DircetCall Request.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			return responseMessage;
		}

		private void CalculateResponseMessage(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage)
		{
			Nullable<CryptographyAlgorithmType> cryptographyAlgorithmType = null;

			if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps != null && dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.Any())
				cryptographyAlgorithmType = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].CryptographyAlgorithm;

			if (cryptographyAlgorithmType != null && responseMessage?.Content != null)
			{
				var response = Cryptography.HexStringToByteArray(responseMessage.Content);
				dispatcherMessage.EndPointResponse = _cryptographyService.DecodeMessage(response, cryptographyAlgorithmType);
			}
			else
				dispatcherMessage.EndPointResponse = responseMessage?.Content;

			dispatcherMessage.ResponseCookies = responseMessage?.Cookies;
			dispatcherMessage.ContentType = responseMessage?.ContentType;
			dispatcherMessage.ResponseHeaders = responseMessage?.Headers?.ToDictionary(d => d.Key, d => d.Value);
			dispatcherMessage.ResponseMessages.Add(responseMessage);
			dispatcherMessage.StatusCode = (HttpStatusCode)responseMessage?.HttpStatusCode;
			dispatcherMessage.IsSuccessStatusCode = responseMessage?.IsSuccessStatusCode ?? false;
			dispatcherMessage.RequestResponse.EsbResponseTimes += responseMessage?.EsbResponseTime + ",";
			responseMessage.ProxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri;
			_logger.ManageDispatcherInfo($"Res HttpStatus: {responseMessage?.HttpStatusCode} => {((HttpStatusCode)responseMessage?.HttpStatusCode).ToSafeString()} - IsSuccessStatus: {responseMessage?.IsSuccessStatusCode} - Res ContentType: {responseMessage?.ContentType ?? "Null"}"
                , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			switch (responseMessage.HttpStatusCode)
			{
				case (int)HttpStatusCode.RequestTimeout when dispatcherMessage.GetSkipProviderErrors() == 0:
					{
						_logger.ManageDispatcherWarning($"HttpRes Msg is TimeOut.");
						if (dispatcherMessage.Transactions.Any())
							dispatcherMessage.Transactions.Last().RsCode = 804;
						throw ServiceBusClientException.HttpResponseMessageTimeOut();
					}
				case (int)HttpStatusCode.RequestTimeout when dispatcherMessage.GetSkipProviderErrors() != 0:
					{
						_logger.ManageDispatcherWarning($"HttpRes TimeOut Skipped Except ByConfig DB!!!");
						if (dispatcherMessage.Transactions.Any())
							dispatcherMessage.Transactions.Last().RsCode = 804;
						break;
					}
				default:
					{
						if (!responseMessage.IsSuccessStatusCode && dispatcherMessage.GetSkipProviderErrors() != 0)
						{
							_logger.ManageDispatcherWarning($"HttpRes NotSuccess Skipped Except ByConfig DB!!!");
							if (dispatcherMessage.Transactions.Any())
								dispatcherMessage.Transactions.Last().RsCode = 805;
						}
						else if (!responseMessage.IsSuccessStatusCode && string.IsNullOrWhiteSpace(responseMessage.Content))
						{
							_logger.ManageDispatcherWarning($"HttpRes NotSuccess NoContent In Res.");
							if (dispatcherMessage.Transactions.Any())
								dispatcherMessage.Transactions.Last().RsCode = 805;
							throw ServiceBusServerException.ErrorInHttpResponseMessage((HttpStatusCode)responseMessage.HttpStatusCode);
						}

						break;
					}
			}
		}

		private void CheckActiveMqIsEnabled()
		{
			if (!SystemSettings.QueueConfiguration.IsQueueEnable)
				throw new Exception("AMQ is Disable Check AppSetting");
		}

		#endregion

		#region DirectHttpSend

		//private async Task<HttpRequestMessage> GenerateHttpRequestAsync(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, IRequestBuilder requestBuilder)
		//{
		//    HttpRequestMessage httpRequest = null;
		//    try
		//    {
		//        httpRequest = await requestBuilder.CreateHttpRequest(dispatcherMessage, redirectRequestHelper);
		//        byte[] endPointRequestBody = { };
		//        if (httpRequest.Method != HttpMethod.Get)
		//            await requestBuilder.BuildHttpRequestMessage(dispatcherMessage, redirectRequestHelper, httpRequest);

		//        dispatcherMessage.AcceptEncoding?.Split(',').Select(StringWithQualityHeaderValue.Parse).ToList().ForEach(a =>
		//        {
		//            httpRequest.Headers.AcceptEncoding.Add(a);
		//        });

		//        if (dispatcherMessage.RequestHeaders != null)
		//            foreach (KeyValuePair<string, string[]> header in dispatcherMessage.RequestHeaders)
		//            {
		//                httpRequest.Headers.TryAddWithoutValidation(header.Key.Trim(), header.Value);
		//            }

		//        httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, errors) =>
		//        {
		//            _logger.UsingNoCertificate();
		//            return true;
		//        });
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.ManageDispatcherException("GenerateHttpRequestAsync Exception Message: " + ex.Message, ex);
		//        throw ServiceBusServerException.ErrorInHttpRequestMessage();
		//    }
		//    return httpRequest;
		//    // ModuleEndpointCertificateModel moduleEndpoint = await _requestManager.GetModuleEndpointAsync(dispatcherMessage.EndPointModel.ModuleEndPointId);

		//    //ServicePointManager.MaxServicePointIdleTime
		//    // switch (moduleEndpoint.SSLPolicy)
		//    //{
		//    // case ModuleEndpointSSLPolicy.ExactCertificate:
		//    //if (moduleEndpoint.Certificate == null)
		//    //{
		//    //    httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, __) =>
		//    //    {
		//    //        _logger.NoCertificateUploaded();
		//    //        return false;
		//    //    });
		//    //}
		//    //else
		//    //{
		//    //    httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((cert, _) =>
		//    //    {
		//    //        _logger.UsingExactCertificate();
		//    //        using (X509Certificate2 certificate = new X509Certificate2(moduleEndpoint.Certificate))
		//    //        {
		//    //            return cert.Equals(certificate);
		//    //        }
		//    //    });
		//    //}

		//    //break;
		//    // case ModuleEndpointSSLPolicy.TrustedCertificate:
		//    //httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, errors) =>
		//    //{
		//    //    _logger.UsingTrustCertificate();
		//    //    return errors == SslPolicyErrors.None;
		//    //});
		//    //break;
		//    //case ModuleEndpointSSLPolicy.NoCertificate:
		//    //    httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, errors) =>
		//    //    {
		//    //        _logger.UsingNoCertificate();
		//    //        return true;
		//    //    });
		//    //    break;
		//    //default:
		//    //    {
		//    //        httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, errors) =>
		//    //        {
		//    //            _logger.UsingNoCertificate();
		//    //            return true;
		//    //        });
		//    //        break;
		//    //    }
		//    //}

		//}

		//private async Task<ResponseMessage> SendHttpRequest(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper)
		//{
		//    _logger.ManageDispatcherInfo("Try to Call Direct SendHttpRequest...");
		//    ResponseMessage responseMessage = null;
		//    using (var httpRequest = await GenerateHttpRequestAsync(dispatcherMessage, redirectRequestHelper, _requestBuilderFactory.GetService(dispatcherMessage.ContentType)))
		//        responseMessage = await _requestManager.SendRequestAsync(httpRequest, dispatcherMessage.GetRequestTimeout(), dispatcherMessage.OutPutTransformHeaders);
		//    _logger.ManageDispatcherInfo("Call Direct SendHttpRequest finished.");
		//    return responseMessage;
		//}

		#endregion

		#region AddToQueueHttp 
		public async Task AddTrxListToQueue(DispatcherMessage dispatcherMessage)
		{
			_logger.ManageDispatcherInfo($@"Trx Count: {dispatcherMessage.Transactions.Count}* Irreversible Stat:{dispatcherMessage.Irreversible}"
				, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			var isTypeOfReverseInProgress = false;
			CustomList<Transaction> transactions = new CustomList<Transaction>(dispatcherMessage, transactionStorageTemporaryManager);
			if (!string.IsNullOrEmpty(dispatcherMessage.TransactionId) && !dispatcherMessage.Transactions.Any())
			{
				transactions.Add(new Transaction<ReverseTransactionModel>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, null, TransactionKind.ReverseInProgressTransaction));
				isTypeOfReverseInProgress = true;
			}

			var isAllSubTrxSuccess = false;
			if (dispatcherMessage.Transactions.Any())
				isAllSubTrxSuccess = dispatcherMessage.Transactions.All(a => a.RsCode == 1);

			if (dispatcherMessage.Transactions.Any() &&
			!string.IsNullOrEmpty(dispatcherMessage.TransactionId) &&
			!dispatcherMessage.Transactions.All(c => c.DataKindName.Contains("Reverse")))
			{
				var reqContent = dispatcherMessage.RequestResponse.IncomingHttpRequestBody;
				transactions.AddRange(dispatcherMessage.Transactions.Where(a => !a.DataKindName.Contains("Reverse")));

				if (!dispatcherMessage.IsServiceLevelTransaction)
				{
					var transactionObject = new TransactionSmallUpdateModel
					{
						ResponseBody = dispatcherMessage.RequestResponse.OutComingHttpResponseBody,
						RequestBody = reqContent.Length > 4000 ? reqContent.Substring(0, 3990) + "..." : reqContent,
						EsbRequestZone = dispatcherMessage.RequestResponse.ExecutorZone,
						RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
						RequestDateTime = dispatcherMessage.RequestResponse.RequestDateTime,
						ModuleId = dispatcherMessage.RequestResponse.Module.Id,
						ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id,
						EsbResponseTimes = dispatcherMessage.RequestResponse.EsbResponseTimes,
						ProxyResponseTimes = dispatcherMessage.RequestResponse.ProxyResponseTimes,
						RsCode = dispatcherMessage.Transactions.Where(a => !a.DataKindName.Contains("Reverse")).All(a => a.RsCode == 1) ? 1 : 0,
						TransactionKindStep = string.Join(",", dispatcherMessage.Transactions.Where(a => !a.DataKindName.Contains("Reverse")).Select(s => s.DataKindName)).TrimEnd(','),

						AllowUpdateTranactionState = dispatcherMessage.AllowUpdateTranactionState
					};
					transactions.Add(new Transaction<TransactionSmallUpdateModel>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.UpdateTransaction));
				}
				if (dispatcherMessage.Transactions.Any(c => c.DataKindName.Contains("Reverse")))
					transactions.AddRange(dispatcherMessage.Transactions.Where(a => a.DataKindName.Contains("Reverse")));

			}
			else if (dispatcherMessage.Transactions.Any())
			{
				transactions.AddRange(dispatcherMessage.Transactions);
				_logger.ManageDispatcherInfo("TrxList contains just rev.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			}
			else
				_logger.ManageDispatcherInfo("Trx not Set in Dispatcher.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			if (!dispatcherMessage.Irreversible && dispatcherMessage.ReverseActivation && dispatcherMessage.Transactions.Any())
			{
				var reverses = dispatcherMessage.Transactions.Select(trxId => trxId.TransactionId).Distinct()
				.Select(trxId => new Transaction<ReverseTransactionModel>(trxId, dispatcherMessage.ClientId,
				new ReverseTransactionModel
				{
					EsbRequestZone = dispatcherMessage.RequestResponse.ExecutorZone,
					RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
					ModuleId = dispatcherMessage.RequestResponse.Module.Id,
					ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id,

				}, TransactionKind.Reverse))
				.ToList();

				transactions.AddRange(reverses);

				_logger.ManageDispatcherInfo($"Add Rev Trx To List Count: {reverses.Count}.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			}

			dispatcherMessage.Transactions = new CustomList<Transaction>(
			transactions.Select((a, index) => new Transaction
			{
				TransactionId = a.TransactionId,
				TransactionObject = a.TransactionObject,
				DataKind = a.DataKind,
				DataKindName = a.DataKindName,
				ClientId = a.ClientId,
				Index = index,
				RequestId = dispatcherMessage.RequestId,
				SenderNodeKey = a.SenderNodeKey,
				RsCode = a.RsCode,
				CreateDateTime = a.CreateDateTime,
				SkipFailedReverse = a.SkipFailedReverse,
				PaymentTimeout = a.PaymentTimeout,
				Irreversible = a.Irreversible,
				ExtraData = a.ExtraData,
				IsAllSubTrxSuccess = isAllSubTrxSuccess,
				State = a.State,
				RequestZone = a.RequestZone,
			}).ToList());

			BatchTransaction batchTransaction = null;
			bool result;
			if (isTypeOfReverseInProgress)
			{
				var qMessage = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(dispatcherMessage.Transactions), QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseInProgress));
				(result, batchTransaction) = await _requestManager.SendingRangeTrxToQueueWithBatchTransactionReturnModelAsync(qMessage);
				if (result)
				{
					await transactionStorageTemporaryManager.RemoveTransaction(dispatcherMessage.Transactions[0].TransactionId);
					return;
				}
			}
			else
			{
				var insertTransactionsSync = Convert.ToBoolean(dispatcherMessage.StaticValues["InsertTransactionsSync"]);
				QueueExecutorZone queueExecutorZone = GetExecuterZone(insertTransactionsSync, dispatcherMessage.TransactionQueue); ;
				if (insertTransactionsSync)
				{
					var qMessage = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(dispatcherMessage.Transactions), queueExecutorZone);
					(result, batchTransaction) = await _requestManager.SendingRangeTrxToQueueWithBatchTransactionReturnModelSync(qMessage);
					if (result)
					{
						await transactionStorageTemporaryManager.RemoveTransaction(dispatcherMessage.Transactions[0].TransactionId);
						return;
					}
				}
				else
				{
					var qMessage = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(dispatcherMessage.Transactions), queueExecutorZone);
					(result, batchTransaction) = await _requestManager.SendingRangeTrxToQueueWithBatchTransactionReturnModelAsync(qMessage);
					if (result)
					{
						await transactionStorageTemporaryManager.RemoveTransaction(dispatcherMessage.Transactions[0].TransactionId);
						return;
					}
				}
			}
			await SaveTransaction(dispatcherMessage, batchTransaction);
		}


		private QueueExecutorZone GetExecuterZone(bool InsertTransactionsSync, string transactionQueue)
        {
            if (string.IsNullOrWhiteSpace(transactionQueue))
            {
                if (InsertTransactionsSync)
                    return QueueExecutorZoneManager.GetOrAdd($"trx{ActiveMqQueueName.TransactionsSync}");


                return QueueExecutorZoneManager.GetOrAdd($"trx{ActiveMqQueueName.Transactions}");
            }

            if (InsertTransactionsSync)
                return QueueExecutorZoneManager.GetOrAdd($"trx{transactionQueue}Sync");

            return QueueExecutorZoneManager.GetOrAdd($"trx{transactionQueue}");
        }
        private static bool CheckServiceLevelTransactionReverceAndContinueState(DispatcherMessage dispatcherMessage, ILogger logger)
		{
			if (dispatcherMessage.IsServiceLevelTransaction)
			{
				if (dispatcherMessage.Transactions.Any(m => m.DataKindName.Contains("Reverse")))
					dispatcherMessage.IsServiceLevelTransactionReverse = true;

				logger.LogWithState($"ServiceLevelTransaction active, AddTrxListToQueue managed by parent, has reverse: {dispatcherMessage.IsServiceLevelTransactionReverse}" , 
					dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

				return false;
			}
			return true;
		}

		private async Task SaveTransaction(DispatcherMessage dispatcherMessage, BatchTransaction batchTransaction)
		{
			await _requestManager.SaveTransactionsToDataBase(
						   batchTransaction?.ToSafeJson(),
						   dispatcherMessage.Transactions[0].TransactionId,
						   dispatcherMessage.Transactions[0].RequestId,
						   string.Join(",", dispatcherMessage.Transactions.Select(trx => trx.DataKindName)),
							SystemSettings.DispatcherOptions.CurrentZone,
							batchTransaction.NMSCorrelationID);
		}

		private IQueueSendProxyMessage CreateActiveMqSendProxyMessage(DispatcherMessage dispatcherMessage)
		{
			IQueueMessageInternal queueMessage = null;

			switch (dispatcherMessage.RequestMode)
			{
				case ProxyReqKind.HttpRequest:
					{
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = DispatcherMessageHttpReq.Set(dispatcherMessage).ToJson(true),
							DataKind = (int)ProxyReqKind.HttpRequest,
							DataKindName = ProxyReqKind.HttpRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};
						_logger.HttpRequestUrl(dispatcherMessage);
						_logger.ManageDispatcherInfo(dispatcherMessage.RequestHeaders, dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} HttpReq", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
				case ProxyReqKind.QueueRequest:
					{
						// var cryptographyAlgorithmType = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex]?.CryptographyAlgorithm;
						CryptographyAlgorithmType? cryptographyAlgorithmType = null;

						if (dispatcherMessage.ModuleApiSteps != null && dispatcherMessage.ModuleApiSteps.Any())
							if (dispatcherMessage.ModuleApiSteps[dispatcherMessage.MediatorIndex].CryptographyAlgorithm != null)
								cryptographyAlgorithmType = dispatcherMessage.ModuleApiSteps[dispatcherMessage.MediatorIndex].CryptographyAlgorithm;


						if (SystemSettings.DispatcherOptions.AllowMock && dispatcherMessage.UseSimulator())
						{
							dispatcherMessage.QueueRequest.ConnectionUriString = SystemSettings.QueueConfiguration.SimulatorConnectionUri;
							_logger.LogWithState($"SimulatorUri:{dispatcherMessage.QueueRequest.ConnectionUriString}" , 
								dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
							var req = new QueueRequestMessageModel
							{
								Body = dispatcherMessage.QueueRequest.ReadWriteMode == QueueRequestReadWrite.ByteMessage ? dispatcherMessage.QueueRequest.ByteContent.ConvertToString() : dispatcherMessage.QueueRequest.TextContent,
								Route = dispatcherMessage.GetMediatorName(),
								CoRelationId = dispatcherMessage.RequestId,
								Headers = new Dictionary<string, string>()
								{
									{"ApiKey", SystemSettings.DispatcherOptions.ESBApiKey },
									{"ESBRequestGUID", dispatcherMessage.RequestId }
								}
							};

							if (cryptographyAlgorithmType != null)
							{
								var encode = _cryptographyService.EncodeMessage(dispatcherMessage.QueueRequest.Content, cryptographyAlgorithmType);
								req.Body = Cryptography.ByteArrayToHexString(encode);
							}

							dispatcherMessage.QueueRequest.TextContent = req.ToJson();
							dispatcherMessage.QueueRequest.ReadWriteMode = QueueRequestReadWrite.TextMessage;
							dispatcherMessage.QueueRequest.WriteQueue = "Simulator-Request";
							dispatcherMessage.QueueRequest.ReadQueue = "Simulator-Response";
							dispatcherMessage.QueueRequest.ConnectionName = "Simulator";
						}
						else if (cryptographyAlgorithmType != null)
						{
							var encode = _cryptographyService.EncodeMessage(dispatcherMessage.QueueRequest.Content, cryptographyAlgorithmType);
							var hexString = Cryptography.ByteArrayToHexString(encode);
							dispatcherMessage.QueueRequest.Content = hexString;
							dispatcherMessage.QueueRequest.TextContent = hexString;
						}

						dispatcherMessage.QueueRequest.ExtraInfo = dispatcherMessage.ExtraInfo;
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = dispatcherMessage.QueueRequest.ToJson(true),
							DataKind = (int)ProxyReqKind.QueueRequest,
							DataKindName = ProxyReqKind.QueueRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};
						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} {dispatcherMessage.QueueRequest.ToString()}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
				case ProxyReqKind.DbRequest:
					{
						dispatcherMessage.DbRequest.ExtraInfo = dispatcherMessage.ExtraInfo;
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = dispatcherMessage.DbRequest.ToJson(true),
							DataKind = (int)ProxyReqKind.DbRequest,
							DataKindName = ProxyReqKind.DbRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};
						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} {dispatcherMessage.DbRequest.ToString()}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
				case ProxyReqKind.FtpRequest:
					{
						dispatcherMessage.FtpRequest.ExtraInfo = dispatcherMessage.ExtraInfo;
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = dispatcherMessage.FtpRequest.ToJson(true),
							DataKind = (int)ProxyReqKind.FtpRequest,
							DataKindName = ProxyReqKind.FtpRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};

						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} {dispatcherMessage.FtpRequest.ToString()}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
				case ProxyReqKind.MailRequest:
					{
						dispatcherMessage.MailRequest.ExtraInfo = dispatcherMessage.ExtraInfo;
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = dispatcherMessage.MailRequest.ToJson(true),
							DataKind = (int)ProxyReqKind.MailRequest,
							DataKindName = ProxyReqKind.MailRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};

						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} {dispatcherMessage.MailRequest.ToString()}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
				case ProxyReqKind.SftpRequest:
					{
						dispatcherMessage.SftpRequest.ExtraInfo = dispatcherMessage.ExtraInfo;
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = dispatcherMessage.SftpRequest.ToJson(true),
							DataKind = (int)ProxyReqKind.SftpRequest,
							DataKindName = ProxyReqKind.SftpRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};

						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} {dispatcherMessage.SftpRequest.ToString()}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
				case ProxyReqKind.KafkaRequest:
					{
						dispatcherMessage.KafkaRequest.ExtraInfo = dispatcherMessage.ExtraInfo;
						queueMessage = new ActiveMqProxyMessage
						{
							MessageBody = dispatcherMessage.KafkaRequest.ToJson(true),
							DataKind = (int)ProxyReqKind.KafkaRequest,
							DataKindName = ProxyReqKind.KafkaRequest.ToString(),
							ClientId = dispatcherMessage.ClientId,
							RequestId = dispatcherMessage.RequestId,
							SendAckBefore = dispatcherMessage.SendAckBeforeProcess
						};

						_logger.ManageDispatcherInfo($"Send RRM IsSync:{dispatcherMessage.IsSyncQueueRequest} {dispatcherMessage.KafkaRequest.ToString()}", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
						break;
					}
			}

			return ActiveMqSendProxyMessage.Create(queueMessage, dispatcherMessage.GetMediatorZone(), dispatcherMessage.GetRequestTimeout());
		}
		#endregion

		#region SameSession

		public enum SameSessionResponseType
		{
			Normal,
			Break,
			Continue
		}

		private async Task<SameSessionResponseType> RunInflows(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage)
		{
			XDocument usecaseXml = null;
			var bodyByte = dispatcherMessage.BodyBytes;
			var (firstIndex, lastIndex) = dispatcherMessage.SameSessionRange;
			_logger.LogWithState($"Start SameSession inflows from index {firstIndex} to {lastIndex}." , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

			var reponse = SameSessionResponseType.Normal;

			while (dispatcherMessage.MediatorIndex <= lastIndex)
			{
				dispatcherMessage.ClearInMediatorSteps();
				responseMessage.EsbResponseTime = 0;
				responseMessage.ProxyResponseTime = 0;
				_mediatorName = dispatcherMessage.GetMediatorName();
				var timeDiff = DateTime.Now.Subtract(dispatcherMessage.StartTime);

				if (timeDiff > dispatcherMessage.TotalApiProgressTimeOut)
					throw ServiceBusClientException.HttpResponseMessageTimeOut();

				_logger.ManageDispatcherInfo($"{_mediatorName} Proc Start MediatorIndex: {dispatcherMessage.MediatorIndex}, SameSession.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

				dispatcherMessage.GetIrreversible();
				dispatcherMessage.SetEndPoint();

				await _requestManager.MediatorHandler.CallInFlowMediator(dispatcherMessage, _requestManager);

				var currentTrxList = new CustomList<Transaction>(dispatcherMessage, transactionStorageTemporaryManager);
				foreach (var item in dispatcherMessage.Transactions)
					currentTrxList.BaseAdd(item);

				dispatcherMessage.SameSessionTransactionPart.Add(dispatcherMessage.MediatorIndex, currentTrxList);

				if (!dispatcherMessage.FlowState)
				{
					_logger.ManageDispatcherInfo("FlowState Set False Break Loop after inflow. SameSession", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
					reponse = SameSessionResponseType.Break;
					break;
				}

				if (!string.IsNullOrWhiteSpace(dispatcherMessage.X_Www_Form_Urlencoded_Content) && !dispatcherMessage.IsPreMediationStep)
					if (usecaseXml == null)
					{
						usecaseXml = XDocument.Parse(dispatcherMessage.X_Www_Form_Urlencoded_Content);
					}
					else
					{
						var newUsecaseXml = XDocument.Parse(dispatcherMessage.X_Www_Form_Urlencoded_Content);

						usecaseXml.Root?.Element("usecases")?
						.Add(newUsecaseXml.Root?.Element("usecases").ToXDocumentRemoveRoot().Nodes());
					}

				dispatcherMessage.MediatorIndex += 1;
			}

			dispatcherMessage.MediatorIndex -= 1;
			dispatcherMessage.BodyBytes = bodyByte;
			dispatcherMessage.X_Www_Form_Urlencoded_Content = usecaseXml?.Root.ToSafeString() ?? "";
			return reponse;
		}

		private async Task RunOutflows(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage)
		{
			try
			{
				JObject res = new JObject();

				if (!dispatcherMessage.EndPointResponse.StartsWith("<list"))
					dispatcherMessage.EndPointResponse = $"<list>{dispatcherMessage.EndPointResponse}</list>";

				XDocument usecaseXml = XDocument.Parse(dispatcherMessage.EndPointResponse);
				var responses = usecaseXml.Root.Nodes().ToList();
				var (firstIndex, lastIndex) = dispatcherMessage.SameSessionRange;
				dispatcherMessage.MediatorIndex = firstIndex;
				_logger.LogWithState($"Start SameSession outflows from index {firstIndex} to {lastIndex}." , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

				while (dispatcherMessage.MediatorIndex <= lastIndex)
				{
					dispatcherMessage.EndPointResponse = responses
						.ElementAtOrDefault(dispatcherMessage.MediatorIndex - firstIndex)?.ToSafeString()
						?? responses.Last().ToSafeString();

					dispatcherMessage.Transactions = dispatcherMessage.SameSessionTransactionPart[dispatcherMessage.MediatorIndex];

					await _requestManager.MediatorHandler.CallOutFlowMediator(dispatcherMessage, _requestManager);

					var jsonResponse = JObject.Parse(dispatcherMessage.EndPointResponse);

					if (!jsonResponse.GetValue("IsSuccess").ToSafeBool())
						res = new JObject();

					var extraProps = jsonResponse.Properties().Where(a => !new string[] { "resultdata", "issuccess", "message", "rscode" }.Contains(a.Name.ToLower()));

					if (extraProps != null && extraProps.Any())
					{
						jsonResponse = JObject.Parse(dispatcherMessage.EndPointResponse.JsonDeserialize<EsbResponseModel>().ToJson());
						var newResultDic = new Dictionary<string, object>();
						newResultDic["ResultData"] = extraProps.ToDictionary(x => x.Name, x => x.Value);
						jsonResponse.Merge(JObject.Parse(newResultDic.ToJson()), new JsonMergeSettings
						{
							MergeArrayHandling = MergeArrayHandling.Union
						});
					}

					res.Merge(jsonResponse, new JsonMergeSettings
					{
						MergeArrayHandling = MergeArrayHandling.Union
					});

					dispatcherMessage.MediatorIndex += 1;
				}

				dispatcherMessage.EndPointResponse = res.ToJson();
			}
			catch (Exception)
			{
				AddSameSessionTrx(dispatcherMessage);
				throw;
			}
			AddSameSessionTrx(dispatcherMessage);

		}

		private void AddSameSessionTrx(DispatcherMessage dispatcherMessage)
		{
			dispatcherMessage.MediatorIndex -= 1;
			var lastRscode = dispatcherMessage.Transactions.Last().RsCode;
			if (lastRscode != 1)
				foreach (var item in dispatcherMessage.SameSessionTrxIndexes)
					dispatcherMessage.Transactions[item].RsCode = lastRscode;

			//var samesessionTrx = new Transaction<SameSessionTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, new SameSessionTransaction()
			//{
			//    SameSessionIndexes = dispatcherMessage.SameSessionTrxIndexes
			//    .Select(a => a.ToString())
			//    .Aggregate((a, b) => a + "," + b),
			//    DataKind = (int)TransactionKind.SameSession,
			//}, TransactionKind.SameSession)
			//{
			//    RsCode = lastRscode
			//};
			//dispatcherMessage.Transactions.Add(samesessionTrx);
			dispatcherMessage.SameSessionTrxIndexes = new List<int>();
			dispatcherMessage.MediatorIndex += 1;
		}
		private async Task<SameSessionResponseType> ExecAsSameSession(DispatcherMessage dispatcherMessage, ResponseMessage responseMessage)
		{

			var res = await RunInflows(dispatcherMessage, responseMessage);
			if (res != SameSessionResponseType.Normal)
				return res;

			var redirectRequestHelper = _redirectRequestHelperFactory.GetHandler(dispatcherMessage.ESBConnectionType, dispatcherMessage.ModuleType);
			try
			{
				await ExecuteRequestAsync(dispatcherMessage, responseMessage, redirectRequestHelper);
			}
			catch (Exception)
			{
				AddSameSessionTrx(dispatcherMessage);
				throw;
			}
			await RunOutflows(dispatcherMessage, responseMessage);

			return res;
		}

		#endregion

		#region Headers

		private void CalcHeader(DispatcherMessage dispatcherMessage)
		{
			var hasStep = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps != null && dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.Any();

			var useModuleHeader = (dispatcherMessage.RequestResponse.Module.RequestModuleApi.TotalHeaderKeys == null || !dispatcherMessage.RequestResponse.Module.RequestModuleApi.TotalHeaderKeys.Any())
								   && ((!hasStep) || (hasStep && !dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.Any(a => a.TotalHeaderKeys != null && a.TotalHeaderKeys.Any())));

			if (useModuleHeader)
				return;

			if (dispatcherMessage.RequestHeaders != null && dispatcherMessage.RequestHeaders.Any())
				foreach (var item in dispatcherMessage.RequestHeaders)
					dispatcherMessage.RequestResponse.RequestHeaders[item.Key] = item.Value;

			dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
			dispatcherMessage.OutPutTransformHeaders = new List<TransformHeaderModel>();

			// Input Headers
			if (hasStep)
				foreach (var item in dispatcherMessage.RequestResponse.RequestHeaders.Where(n => dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].TotalHeaderKeys.Any(a => n.Key.ToLower() == a.Name.ToLower() && a.Type == HeaderType.Input)))
					dispatcherMessage.RequestHeaders[item.Key] = item.Value;

			foreach (var item in dispatcherMessage.RequestResponse.RequestHeaders.Where(n => dispatcherMessage.RequestResponse.Module.RequestModuleApi.TotalHeaderKeys.Any(a => n.Key.ToLower() == a.Name.ToLower() && a.Type == HeaderType.Input)))
				dispatcherMessage.RequestHeaders[item.Key] = item.Value;

			var transformInputHeaders = SystemSettings.RequestManagerOptions.StaticTransformInputHeaders.SplitString(",");
			foreach (var item in dispatcherMessage.RequestResponse.RequestHeaders.Where(a => transformInputHeaders.Any(s => s == a.Key)).ToList())
				dispatcherMessage.RequestHeaders[item.Key] = item.Value;

			// Output Headers
			if (hasStep)
			{
				var transformHeaderOutpuModelsApiSteps = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex]
					.TransformHeaders.Where(h => h.HeaderType == HeaderType.Output);

				foreach (var item in transformHeaderOutpuModelsApiSteps)
					if (!dispatcherMessage.OutPutTransformHeaders.Any(s => s.IncomingName.ToLower() == item.IncomingName.ToLower()))
						dispatcherMessage.OutPutTransformHeaders.Add(item);
			}

			foreach (var item in dispatcherMessage.RequestResponse.Module.RequestModuleApi.TransformHeaders.Where(h => h.HeaderType == HeaderType.Output))
				if (!dispatcherMessage.OutPutTransformHeaders.Any(s => s.IncomingName.ToLower() == item.IncomingName.ToLower()))
					dispatcherMessage.OutPutTransformHeaders.Add(item);
		}

		#endregion

		public bool IsValidAccessClient(DispatcherMessage dispatcherMessage)
		{
			if (dispatcherMessage.ModuleApiSteps == null || !dispatcherMessage.ModuleApiSteps.Any()) return true;

			if (dispatcherMessage.ModuleApiSteps.Count < dispatcherMessage.MediatorIndex) return true;

			var model = dispatcherMessage.ModuleApiSteps[dispatcherMessage.MediatorIndex];

			if (model == null) return true;

			if (!model.IsActive) return false;

			if (model.ModuleApiStepClients == null || !model.ModuleApiStepClients.Any()) return true;

			if (model.ClientAccessKind == ClientAccessKind.BlackList)
			{
				if (!model.ModuleApiStepClients.Any(s => s.ClientId == dispatcherMessage.ClientId))
					return true;
				else
					_logger.LogWithState($"Client is in MediatorStepBlackList." , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			}
			else if (model.ClientAccessKind == ClientAccessKind.WhiteList)
			{
				if (model.ModuleApiStepClients.Any(s => s.ClientId == dispatcherMessage.ClientId))
					return true;
				else
					_logger.LogWithState($"Client isnt in MediatorStepWhiteList. ", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
			}

			return false;
		}

		#region Helper Methods

		private bool ShouldProcessData(List<(string, string)> data, string destination)
			=> data?.Count > 0 && !string.IsNullOrWhiteSpace(destination);

		private TimeSpan GetTimeToLive()
		{
			try
			{
				return ToTimeSpan(_configuration
						  .GetSection(nameof(RequestManagerOptions))
						  .GetValue<double>(nameof(RequestManagerOptions.RecordStepDataTTL)));
			}
			catch
			{
				return new TimeSpan();
			}
		}

		private async Task StoreDataBasedOnDestination(string destination, string cacheKey,
			List<(string, string)> data, JsonSerializerSettings jsonSerializerSettings, TimeSpan ttl)
		{
			switch (destination.ToLowerInvariant())
			{
				case "redis":
					await _cacheService.SetAsync(cacheKey, data, jsonSerializerSettings, ttl);
					break;

				// Future destinations can be added here

				default:
					_logger.LogWarning("Unsupported storage destination: {Destination}", destination);
					break;
			}
		}

		private void LogMissingTtlConfiguration()
			=> _logger.ManageDispatcherException("TTL parameter was not found in configuration");

		private void LogTtlConfigurationError(Exception ex)
			=> _logger.ManageDispatcherException(
					$"Invalid RecordStepDataTTL value: {ex.Message}",
					ex);

		private void LogStorageError(string requestId, string destination, Exception ex)
			=> _logger.ManageDispatcherException(
					$"Failed to record step data - Request: {requestId}, Destination: {destination}",
					ex);

		public TimeSpan ToTimeSpan(double seconds)
			=> TimeSpan.FromSeconds(seconds);

		#endregion
	}
}

