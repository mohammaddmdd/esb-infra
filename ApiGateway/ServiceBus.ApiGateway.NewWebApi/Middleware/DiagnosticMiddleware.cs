using Dapper;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using ServiceBus.ApiGateway.Infra;
using ServiceBus.ApiGateway.Infra.Cache.MultipleConnection;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.ORMProvider.Interfaces;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Web;
using Constants = ServiceBus.ApiGateway.Core.Business.Constants;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class DiagnosticMiddleware
    {
        private readonly ILogger<DiagnosticMiddleware> _logger;
        private readonly EsbRequestDelegate _next;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly ValueAssigner _valueAssigner;

        public DiagnosticMiddleware(EsbRequestDelegate next, ILogger<DiagnosticMiddleware> logger,
            IDataBaseEngineHandler dataBaseEngineHandler, ValueAssigner valueAssigner)
        {
            _next = next;
            _logger = logger;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _valueAssigner = valueAssigner;
        }

        public async Task InvokeAsync(RequestContext context, IClientIpUtil clientIpUtil, IRequestManager requestManager, ITimeCalculator timeCalculator)
        {
            using var activity = ObservabilityHelper.AddToTrace("DiagnosticMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.High);
            try
            {
                var reqRes = context.GetRequestResponse();
                bool isAsync = reqRes?.HttpRequestCallType == HttpRequestCallType.AsyncInquiry || reqRes?.HttpRequestCallType == HttpRequestCallType.AsyncCall;

                activity.SetActivityTag("CallType", reqRes?.HttpRequestCallType.ToString());

                CalculateRequestId(context);
                using (LogContext.PushProperty(Constants.RequestId, context.Request.Headers["RequestGUID"].ToSafeString()))
                {
                    if (isAsync)
                        using (LogContext.PushProperty("CallType", $"_{reqRes.HttpRequestCallType}"))
                            await ExecuteAsyncRequest(context, clientIpUtil, requestManager);
                    else
                        await ExecuteOriginalRequest(context, clientIpUtil, requestManager, timeCalculator);
                }

                activity.StopActivity();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                activity.AddActivityException(ex);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
        }

        private async Task ExecuteOriginalRequest(RequestContext context, IClientIpUtil clientIpUtil, IRequestManager requestManager, ITimeCalculator timeCalculator)
        {
            var stopWatch = Stopwatch.StartNew();
            var arrivalDateTime = DateTime.Now;
            var clientIp = clientIpUtil.GetIp(context, SystemSettings.RequestManagerOptions.ForwardIpHeader);
            var requestId = context.Request.Headers.GetValue("RequestGUID")?.FirstOrDefault();

            timeCalculator.SetRequestId(requestId);
            context.RequestResponse ??= new RequestResponseModel
            {
                RequestDateTime = arrivalDateTime,
                RequestSenderIp = clientIp,
                RequestId = requestId,
                RequestUrl = $"{context.Request.Path}",//{Uri.SchemeDelimiter}{context.Request..Authority}{context.Request.Uri.AbsolutePath}
                ExecutorZone = QueueExecutorZoneManager.Deserialize(SystemSettings.DispatcherOptions.CurrentZone),
                ServerPort = context.Connection.LocalPort,
                RequestUri = new Uri($"{context.Request.Scheme}://{context.Request.Host.Value}{context.Request.Path}{context.Request.QueryString}"),
                HttpMethod = Enum.Parse<HttpMethodType>(context.Request.Method, true),
                ContentType = context.Request.ContentType ?? "",
                AcceptEncoding = context.Request.Headers[Constants.Header.AcceptEncoding],
                ContentEncoding = context.Request.Headers[Constants.Header.ContentEncoding],
                IsRequestAsync = context.ValidateHeaderByKeyValue("AsyncRequest", "true"),
                RequestBodyBytes = context.Request.Body,
                HttpRequestCallType = HttpRequestCallType.OriginalCall,
                QueryString = HttpUtility.ParseQueryString(context.Request.QueryString.Value)
            };

            var headers = string.Empty;
            if (context.Request.Headers.Keys.Any())
                headers = context.Request.Headers.Keys.Select(a => $"[{a}]: [{context.Request.Headers[a]}]").Aggregate((a, b) => a + "," + b);

            var uri = new Uri($"{context.Request.Scheme}://{context.Request.Host.Value}{context.Request.Path}");
            _logger.RequestStart(context.Request.Method, uri.ToString(), context.Connection.LocalIpAddress.ToSafeString(), clientIp, headers, context.Connection.Id);

            await _next(context);

            var requestResponse = context.GetRequestResponse();

            string rsCode = string.Empty;

            var log = CreateRequestLog(requestResponse, context.Response.StatusCode, out rsCode);
            if (requestResponse?.Client?.Id != null)
            {
                if (!(requestResponse?.Module?.RequestModuleApi?.DisableRequestLog ?? false))
                {
                    if (SystemSettings.RequestManagerOptions.LogRequestAsync)
                        _ = AddRequestLogAsync(log);
                    else
                        await AddRequestLogAsync(log);
                }

                if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
                {
                    var requestCache = CreateRequestCache(requestResponse);
                    if (requestCache != null)
                    {
                        if (SystemSettings.RequestManagerOptions.PersistRequestCacheAsync)
                            //Dont use await for this method
                            _ = AddRequestCacheAsync(requestCache , requestResponse?.Module?.RequestModuleApi?.LogState);
                        else
                            await AddRequestCacheAsync(requestCache , requestResponse?.Module?.RequestModuleApi?.LogState);
                    }
                }
            }
            stopWatch.Stop();

            (long, long) time = timeCalculator.LogTotalTime();
            _logger.RequestEnd(stopWatch.ElapsedMilliseconds, uri.ToString(), requestResponse, context.Response?.StatusCode, rsCode, time.Item1, time.Item2);
        }

        private void CalculateRequestId(RequestContext context)
        {
            if (!context.Request.Headers.Any(e => e.Key.ToLowerInvariant() == "requestguid"))
                context.Request.Headers.Add(RequestIdentifier.HeaderKey, new[] { Guid.NewGuid().ToString("N") });

            var rId = context.Request.Headers.FirstOrDefault(e => e.Key.ToLowerInvariant() == "requestguid").Value;
            ObservabilityHelper.GetCurrentActivity().SetActivityTag("RId", rId);
        }

        private static List<object> logParams = new List<object>();
        private static readonly SemaphoreSlim DapperReqLogLock = new SemaphoreSlim(1, 1);

        public async Task AddRequestLogAsync(DynamicParameters log)
        {
            var enableBatchRequestLogging = SystemSettings.RequestManagerOptions.EnableBatchRequestLogging;
            var requestLoggingBatchCount = SystemSettings.RequestManagerOptions.RequestLoggingBatchCount;
            if (enableBatchRequestLogging)
            {
                try
                {
                    await DapperReqLogLock.WaitAsync();
                    logParams.Add(log);

                    if (logParams.Count >= requestLoggingBatchCount)
                    {

                        var query = DbRequestModel
                            .CreateRequestLog(
                                requestId: log.Get<string>("RequestId"),
                                connectionName: "ESBDB",
                                timeOut: 120,
                                maxRetryCount: 2,
                                paramList: logParams,
                                dbKind: SystemSettings.RequestManagerOptions.DbType, //DbKind.Sql.ToString(),
                                commandOperator: DbCommandOperator.ExecuteAsyncList,
                                useSingletonConnection: true);

                        var s = await _dataBaseEngineHandler.ComputeAsync(query);

                        logParams = new List<object>();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
                finally
                {
                    DapperReqLogLock.Release();
                }
            }
            else
            {
                try
                {
                    var query = DbRequestModel
                        .CreateRequestLog(
                            requestId: log.Get<string>("RequestId"),
                            connectionName: "ESBDB",
                            timeOut: 120,
                            maxRetryCount: 2,
                            paramList: new List<object>() { log },
                            dbKind: SystemSettings.RequestManagerOptions.DbType,//DbKind.Sql.ToString(),
                            commandOperator: DbCommandOperator.ExecuteAsyncList,
                            useSingletonConnection: true);

                    var s = await _dataBaseEngineHandler.ComputeAsync(query);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
        }
        private async Task ExecuteAsyncRequest(RequestContext context, IClientIpUtil clientIpUtil, IRequestManager requestManager)
        {
            var stopWatch = Stopwatch.StartNew();
            var arrivalDateTime = DateTime.Now;
            RequestResponseModel requestResponse = null;
            var uri = new Uri($"{context.Request.Scheme}://{context.Request.Host.Value}{context.Request.Path}");
            var clientIp = clientIpUtil.GetIp(context, SystemSettings.RequestManagerOptions.ForwardIpHeader);

            try
            {
                var reqBodyString = context.Request.Body?.ConvertToString();

                if (string.IsNullOrEmpty(reqBodyString))
                {
                    _logger.LogWarning($"{requestResponse.HttpRequestCallType} body Empty Ip: {clientIp}");
                    await CreateFailedResponse(context, requestManager , requestResponse);
                    stopWatch.Stop();
                    _logger.RequestEnd(stopWatch.ElapsedMilliseconds, uri.ToString(), requestResponse, context.Response?.StatusCode);
                    return;
                }

                requestResponse = context.GetRequestResponse();

                if (requestResponse.AsyncPattern?.DecryptText(SystemSettings.RequestManagerOptions.EsbSymmetricKey) != requestResponse.RequestId)
                    throw new Exception("AsyncPattern not match");

                requestResponse.RequestDateTime = arrivalDateTime;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"{requestResponse.HttpRequestCallType} Bad Format. Ip: {clientIp} - {ex.Message}");
                await CreateFailedResponse(context, requestManager , requestResponse);
                stopWatch.Stop();
                _logger.RequestEnd(stopWatch.ElapsedMilliseconds, uri.ToString(), null, context.Response?.StatusCode);
                return;
            }

            if (context.RequestResponse == null)
                context.RequestResponse = requestResponse;

            var headers = string.Empty;
            if (requestResponse.RequestHeaders.Keys.Any())
                headers = requestResponse.RequestHeaders.Keys.Select(a => $"[{a}]: [{context.Request.Headers[a]}]").Aggregate((a, b) => a + "," + b);

            _logger.RequestStart(context.Request.Method, uri.ToString(), context.Connection.RemoteIpAddress.ToString(), requestResponse.RequestSenderIp, headers, context.Connection.Id);

            //await _next.Invoke(context);
            await _next(context);
            requestResponse = context.GetRequestResponse();

            stopWatch.Stop();

            _logger.RequestEnd(stopWatch.ElapsedMilliseconds, uri.ToString(), requestResponse, context.Response?.StatusCode);
        }


        private async Task CreateFailedResponse(RequestContext context, IRequestManager requestManager , RequestResponseModel requestResponseModel)
        {
            try
            {
                var response = ResponseMessage.CreateFailed(await requestManager.GetResultMessageByTitle("AuthenticationFailed"), context.Request.ContentType);
                SendResponseToClient(response, context, requestResponseModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Create error response");
            }
        }

        private void SendResponseToClient(ResponseMessage responseMessage, RequestContext context , RequestResponseModel requestResponseModel)
        {
            if (!string.IsNullOrWhiteSpace(responseMessage.ContentType))
            {
                context.Response.ContentType = responseMessage.ContentType;
            }

            context.Response.StatusCode = responseMessage.HttpStatusCode;

            if (responseMessage.Headers != null && responseMessage.Headers.Any())
            {
                foreach (var item in responseMessage.Headers)
                {
                    context.Response.Headers.Add(item.Key, item.Value);
                }
            }

            context.Response.Body = Encoding.UTF8.GetBytes(responseMessage.Content);

            if (requestResponseModel == null)
                requestResponseModel = context.GetRequestResponse();

            if (requestResponseModel?.Module?.RequestModuleApi?.ShowSystemResponseHeaders == true)
                context.Response.Headers[Constants.Header.ResponseSchema] = Constants.ResponseSchema.Endpoint;
        }


        private DynamicParameters CreateRequestLog(RequestResponseModel requestResponseLog, int statusCode, out string rsCode)
        {
            var log = new DynamicParameters();
            rsCode = "Undefined";
            try
            {
                var datetimeNow = DateTime.Now;
                var proxyResTimes = !string.IsNullOrWhiteSpace(requestResponseLog.ProxyResponseTimes) && requestResponseLog.ProxyResponseTimes.Length > 200
                    ? requestResponseLog.ProxyResponseTimes.Substring(0, 196) + "..."
                    : requestResponseLog.ProxyResponseTimes;

                var esbResTimes = !string.IsNullOrWhiteSpace(requestResponseLog.EsbResponseTimes) && requestResponseLog.EsbResponseTimes.Length > 200
                    ? requestResponseLog.EsbResponseTimes.Substring(0, 196) + "..."
                    : requestResponseLog.EsbResponseTimes;

                var fromCache = false;
                if (requestResponseLog.EsbResponseMessage?.Headers?.Keys?.FirstOrDefault(a => a == "FromCache") != null)
                    fromCache = requestResponseLog.EsbResponseMessage.Headers["FromCache"].FirstOrDefault().ToSafeBool();

                var requestUrl = !string.IsNullOrWhiteSpace(requestResponseLog.RequestUrl.ToSafeString()) && requestResponseLog.RequestUrl.ToSafeString().Length > 1024
                    ? requestResponseLog.RequestUrl.ToSafeString().Substring(0, 1023)
                    : requestResponseLog.RequestUrl.ToSafeString();

                var requestId = !string.IsNullOrWhiteSpace(requestResponseLog.RequestId.ToSafeString()) && requestResponseLog.RequestId.ToSafeString().Length > 250
                    ? requestResponseLog.RequestId.ToSafeString().Substring(0, 249)
                    : requestResponseLog.RequestId.ToSafeString();

                var requestBody = requestResponseLog.Module.RequestModuleApi.InsertRequestBody
                    ? requestResponseLog.IncomingHttpRequestBody
                    : null;

                var responseBody = requestResponseLog.Module.RequestModuleApi.InsertResponseBody
                    ? requestResponseLog.OutComingHttpResponseBody.ReadyToLog(requestResponseLog.Module.RequestModuleApi.ModuleApiRegexes?.Where(w => w.LogPort == ModuleApiLogPort.OutcomingHttpResponseBody).ToList(), requestResponseLog.ContentType)
                    : null;

                var rsCodePathes = requestResponseLog.Module.RequestModuleApi.RsCodePath?.Split(',').ToList()
                                    ?? new List<string> { "rscode" };
                rsCode = "";

                var lowerResponseBody = requestResponseLog.OutComingHttpResponseBody.ToSafeString().ToLower();

                var proxyIp = !string.IsNullOrWhiteSpace(requestResponseLog?.EsbResponseMessage?.ProxyIP) && requestResponseLog?.EsbResponseMessage?.ProxyIP.Length > 25
                    ? requestResponseLog?.EsbResponseMessage?.ProxyIP.Substring(0, 24)
                    : requestResponseLog?.EsbResponseMessage?.ProxyIP;

                var proxyEndPointUrl = !string.IsNullOrWhiteSpace(requestResponseLog?.EsbResponseMessage?.ProxyEndPointUrl) && requestResponseLog?.EsbResponseMessage?.ProxyEndPointUrl.Length > 500
                    ? requestResponseLog?.EsbResponseMessage?.ProxyEndPointUrl.Substring(0, 499)
                    : requestResponseLog?.EsbResponseMessage?.ProxyEndPointUrl;

                try
                {
                    if (string.IsNullOrWhiteSpace(lowerResponseBody))
                        rsCode = statusCode >= 200 && statusCode <= 299 ? "1" : "0";
                    else
                    {
                        if (lowerResponseBody.StartsWith('{'))
                            rsCode = _valueAssigner.GetValueFromJson(lowerResponseBody, rsCodePathes)?.ToString();
                        else if (!lowerResponseBody.StartsWith('[') && lowerResponseBody.Contains('<'))
                            rsCode = _valueAssigner.GetValueFromXml(lowerResponseBody, rsCodePathes)?.ToString();
                        else
                            rsCode = statusCode >= 200 && statusCode <= 299 ? "1" : "0";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error in parse responseBody {requestResponseLog.OutComingHttpResponseBody}");
                }


                log.Add("RequestUrl", requestUrl, DbType.String);
                log.Add("SubscriptionApiId", requestResponseLog.SubscriptionApi?.Id, DbType.Int32);
                log.Add("ResponseDateTime", datetimeNow, DbType.DateTime);
                log.Add("ClientId", requestResponseLog.Client?.Id, DbType.Int32);
                log.Add("RequestDateTime", requestResponseLog.RequestDateTime, DbType.DateTime);
                log.Add("EsbRequestZone", requestResponseLog.ExecutorZone.Serialize(), DbType.String);
                log.Add("EsbResponseTimes", esbResTimes, DbType.String);
                log.Add("ProxyResponseTimes", proxyResTimes, DbType.String);
                log.Add("RequestBody", requestBody, DbType.String);
                log.Add("ResponseBody", responseBody, DbType.String);
                log.Add("ModuleApiId", requestResponseLog.Module.RequestModuleApi?.Id, DbType.Int32);
                log.Add("ModuleId", requestResponseLog.Module?.Id, DbType.Int32);
                log.Add("RequestIp", requestResponseLog.RequestSenderIp, DbType.String);
                log.Add("RequestId", requestId, DbType.String);
                log.Add("TotalResponseTime", requestResponseLog.GetProgressedDateTime(datetimeNow), DbType.Double);
                log.Add("IsSuccessStatusCode", statusCode >= 200 && statusCode <= 299, DbType.Boolean);
                log.Add("HttpStatusCode", statusCode, DbType.Int32);
                log.Add("FromCache", fromCache, DbType.Boolean);
                log.Add("HttpRequestCallType", requestResponseLog.HttpRequestCallType.ToString(), DbType.String);
                log.Add("ResponseRsCode", rsCode, DbType.String);
                log.Add("ProxyIp", proxyIp, DbType.String);
                log.Add("ProxyEndPointUrl", proxyEndPointUrl, DbType.String);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
            }
            return log;
        }

        private List<DynamicParameters> CreateRequestCache(RequestResponseModel requestResponse)
        {
            List<DynamicParameters> requestCache = null;

            if (requestResponse.EsbCacheItemModel.Count > 0)
                requestCache = RequestCacheModel.Create(requestResponse);

            return requestCache;
        }

        private static readonly SemaphoreSlim DapperReqCacheLock = new SemaphoreSlim(1, 1);
        public async Task AddRequestCacheAsync(List<DynamicParameters> requestCache , LogState? logState)
        {
            try
            {
                if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
                {
                    _logger.LogWithState("Insert RequestCache Async Data.", logState ?? LogState.Info);
                    if (requestCache.Count > 0)
                    {
                        await DapperReqCacheLock.WaitAsync();
                        var query = DbRequestModel
                            .CreateRequestCache(
                                requestId: requestCache.First().Get<string>("RequestId"),
                                connectionName: "ESBDB",
                                timeOut: 120,
                                maxRetryCount: 2,
                                paramList: requestCache.ToList<object>(),
                                dbKind: SystemSettings.RequestManagerOptions.DbType, //DbKind.Sql.ToString(),
                                commandOperator: DbCommandOperator.ExecuteAsyncList,
                                useSingletonConnection: true);

                        var s = await _dataBaseEngineHandler.ComputeAsync(query);
                    }
                }
                else
                    _logger.LogWithState("Cache is Off" , logState ?? LogState.Info);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Insert RequestCache Async error " + ex.Message);
            }
            finally
            {
                DapperReqCacheLock.Release();
            }
        }

    }

}