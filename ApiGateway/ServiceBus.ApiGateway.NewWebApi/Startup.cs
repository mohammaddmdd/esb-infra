using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using ServiceBus.ApiGateway.Business.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.Models;
using ServiceBus.ApiGateway.NewWebApi.Handler;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.ApiGateway.NewWebApi.MediatorWatcher;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Concurrent;
using StackExchange.Redis;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.Sockets;
using System.Security.Policy;
using DotNet.Extensions.Configuration.Zookeeper;
using org.apache.zookeeper;
using System.Configuration;
using ServiceBus.ApiGateway.Infra.ObjectStorage;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.JobProvider;
using ServiceBus.ApiGateway.Infra.Config;

namespace ServiceBus.ApiGateway.NewWebApi
{
    public class Startup
    {
        private BaseContext _context;

        private List<string> _requestPathList;
        private List<string> _redirectPathList;
        private IConfiguration _configuration;
        private IMemoryCache _memoryCache;
        private IRequestWorker _requestWorker;
        ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
        }
        public void Configure(IApplicationBuilder app,
                              IWebHostEnvironment env,
                              IMemoryCache memoryCache,
                              IBackendCacheService backendCacheService,
                              IInitiateActiveMq initiateActiveMq,
                              IAppBuilder appBuilder,
                              SelfCallAppBuilder selfCallAppBuilder,
                              GroupPipelineAppBuilder groupCallAppBuilder,
                              IServiceProvider services,
                              InitiateKafka kafka,
                              EventBusManagerContainer eventBusManagerContainer,
                              NodeControlManager nodeControlManager,
                              NodeControlUnitConfiguration nodeControlUnitConfiguration,
                              TransactionStorageTemporaryRunner transactionStorageTemporaryRunner,
                              InfraAppSettingHandler infraAppSettingHandler,
                              IJobBootstrapper jobsBootstrapper)
        {
            string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
            _memoryCache = memoryCache;

            //string _zone = string.Empty;
            //if (!string.IsNullOrWhiteSpace(_configuration["ESB_Zone"]))
            //    _zone = _configuration["ESB_Zone"];
            //else
            //    _zone = Environment.GetEnvironmentVariable("ESB_Zone");

            //zookeeper = Environment.GetEnvironmentVariable("ESB_Zookeeper", EnvironmentVariableTarget.Machine);
            //if (string.IsNullOrWhiteSpace(zookeeper))
            //	zookeeper = Environment.GetEnvironmentVariable("ESB_Zookeeper");

            //JObject _appsettings = infraAppSettingHandler.GetInfraAppSettings(Constants.ESB, appVersion, GetIpAddress(), env.IsDevelopment());

            //var configurationRoot = new ConfigurationBuilder()
            //    //.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
            //    //.AddJsonFile("appsettingspernode.json", false, false)
            //    .AddZookeeper(option =>
            //    {
            //        option.ConnectionString = zookeeper;
            //        option.ConnectionTimeout = 60000;
            //        option.RootPath = $"/{NodeType.Esb}/default";
            //        option.SessionTimeout = 60000;
            //    })
            //   .AddZookeeper(option =>
            //   {
            //       option.ConnectionString = zookeeper;
            //       option.ConnectionTimeout = 60000;
            //       option.RootPath = $"/{NodeType.Esb}/{GetIpAddress()}";
            //       option.SessionTimeout = 60000;
            //   })
            //    .Build();

            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();

            var decoder = services.GetService<ConectionStringDecoderEncoderDecoder>();

            var customConfig = _configuration.CreateCustomConfig(decoder);
            _context = BaseContext.CreateContext(new CurrentUser(), customConfig, null /*services.GetRequiredService<ILoggerFactory>()*/);
            //SystemSettings.InitializeSettings(_context.SystemSettings.First().EncryptionKey);

            var items = _configuration.GetSection("RedirectPages").Value.ToSafeString().ToLowerInvariant().SplitString(";");
            _requestPathList = new List<string>();
            _redirectPathList = new List<string>();

            if (items.Any())
            {
                _requestPathList = items
                    .Select(a => a.SplitString(",").Length < 1 ? null : a.SplitString(",")[0])
                    .ToList();

                _redirectPathList = items
                    .Select(a => a.SplitString(",").Length < 2 ? null : a.SplitString(",")[1])
                    .ToList();
            }
            //SystemSettingsJobManager.Init();
            var objectStorageMgr = new SqlObjectStorageManagement(_context);
            Infra.MediatorWatcher.MediatorManagerService.SetAppVersion(appVersion);
            Infra.MediatorWatcher.MediatorManagerService.Init(_memoryCache, objectStorageMgr).Wait();
            var redisConfigurations = _configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>();
            if (redisConfigurations.FillRedisOnInit && redisConfigurations.UseCache)
                Task.Run(async () => await InitializeRedisData(backendCacheService)).Wait();

            appBuilder.UseDiagnostic();
            appBuilder.UseRequestResponseIntercept();
            appBuilder.UseException();
            appBuilder.UseRoute();
            appBuilder.UseAuthenticationMiddleware();
            appBuilder.UseAuthorizeMiddleware();
            appBuilder.UseRequestPattern();
            appBuilder.UseRuleEngineMiddleware();
            appBuilder.UseCacheMiddleware();
            appBuilder.UseRedirectMiddleware();
            var requestPipeLine = appBuilder.Build();

            selfCallAppBuilder.UseDiagnostic();
            selfCallAppBuilder.UseRequestResponseIntercept();
            selfCallAppBuilder.UseException();
            selfCallAppBuilder.UseRoute();
            //selfCallAppBuilder.UseAuthenticationMiddleware();
            //selfCallAppBuilder.UseAuthorizeMiddleware();
            selfCallAppBuilder.UseRequestPattern();
            //selfCallAppBuilder.UseRuleEngineMiddleware();
            selfCallAppBuilder.UseCacheMiddleware();
            selfCallAppBuilder.UseRedirectMiddleware();
            selfCallAppBuilder.Build();

            groupCallAppBuilder.UseRuleEngineMiddleware();
            groupCallAppBuilder.UseCacheMiddleware();
            groupCallAppBuilder.UseRedirectMiddleware();

            nodeControlManager.InitNode(NodeType.Esb, QueueExecutorZoneManager.Deserialize(SystemSettings.DispatcherOptions.CurrentZone), appVersion, nodeControlUnitConfiguration, initiateActiveMq);
            nodeControlManager.AddOption(nameof(SystemSettings.RequestManagerOptions.RefNumberJobEnabled), SystemSettings.RequestManagerOptions.RefNumberJobEnabled.ToString());
            nodeControlManager.AddOption(nameof(SystemSettings.RequestManagerOptions.ThrottleJobEnabled), SystemSettings.RequestManagerOptions.ThrottleJobEnabled.ToString());
            nodeControlManager.AddOption(nameof(SystemSettings.RequestManagerOptions.ThrottleDatabaseBackupDaily), SystemSettings.RequestManagerOptions.ThrottleDatabaseBackupDaily.ToString());
            nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Http, "Http");

            jobsBootstrapper.Wireup();

            ObservabilityHelper.SetNodeKey(nodeControlManager.GetNodeKey());

            var maxs = 0;
            var currentConnections = 0;

            var applicationSettings = _configuration.GetSection("ApplicationSettings").Get<ApplicationSettings>() ?? new();
            ThreadPool.SetMaxThreads(applicationSettings.MaxWorkerThreads.GetValueOrDefault(999999), applicationSettings.MaxCompletionPortThreads.GetValueOrDefault(999999));
            if (applicationSettings.MinWorkerThreads != null || applicationSettings.MinCompletionPortThreads != null)
                ThreadPool.SetMinThreads(applicationSettings.MinWorkerThreads.GetValueOrDefault(10), applicationSettings.MinCompletionPortThreads.GetValueOrDefault(10));

            var stopWatch = Stopwatch.StartNew();
            app.UseHealthChecks(new PathString("/health"));
            app.UseRequestBufferMiddleware();
            app.UseSwaggerUi(config =>
            {
                config.DocumentPath = "/landingPage/swagger.json";
                config.CustomStylesheetPath = "/landingPage/swagger-custom.css";
            });

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(env.WebRootPath, "LandingPage")),
                RequestPath = "/LandingPage"
            });

            app.Use(async (context, next) =>
            {
                if (SystemSettings.RequestManagerOptions.LogInputBody)
                {
                    var requestBodyBytes = context.GetRequestBodyByte();
                    var bodyString = Encoding.UTF8.GetString(requestBodyBytes);
                    StaticLogger.Logger.Information($"Input body: {bodyString}");
                    StaticLogger.Logger.Information($"ConnectionId: {context.Connection.Id}");
                    if (maxs < currentConnections)
                        maxs = currentConnections;

                    ThreadPool.GetAvailableThreads(out var availableThCount, out var completionPortTh);
                    StaticLogger.Logger.Debug("AvailableThCount: " + availableThCount);
                    StaticLogger.Logger.Debug("CompletionPortTh: " + completionPortTh);
                    StaticLogger.Logger.Debug("Current Connection: " + currentConnections);
                    StaticLogger.Logger.Debug("Maximum Connection: " + maxs);
                }
                if (maxs < currentConnections)
                    maxs = currentConnections;

                var requestPath = context.Request.Path.ToString().Trim('/').ToLowerInvariant();
                //env.WebRootPath = $"{env.WebRootPath}LandingPage/index.html";
                var landingPageAddress = Path.Combine(env.WebRootPath, "LandingPage", "index.html");
				async Task RedirectToLandingPage()
                {
                    try
                    {
                        if (File.Exists(landingPageAddress))
                        {
                            string bankName = SystemSettings.RequestManagerOptions.MediatorOptions["BankName"];
                            if (string.IsNullOrEmpty(bankName))
                                bankName = "tin";
                            else
                                bankName = bankName.ToLower().Substring(bankName.Length - 3, 3);


								var fileString = File.ReadAllText(landingPageAddress);
                            fileString = fileString
                                .Replace("</title>", $" [v: {appVersion}]</title>")
                                .Replace("/tin/",$"/{bankName}/");
                            context.Response.ContentType = "text/html;charset=utf-8";
                            await context.Response.WriteAsync(fileString);
                        }
                    }
                    catch
                    {
                        //just for syntax error
                        await next();
                    }
                }

                if (context.Request.QueryString.Value.ToLower().EndsWith("wsdl") ||
                    context.Request.QueryString.Value.ToLower().Replace("?", "").StartsWith("xsd"))
                {

                    var wsdlRelativeAddress = _configuration.GetSection("WsdlAddress").Value.ToString();
                    wsdlRelativeAddress += context.Request.Path.ToString().Trim('/');
                    var xmlAddress = wsdlRelativeAddress + "/" + context.Request.QueryString.Value.Replace("?", "") + ".xml";
                    if (File.Exists(xmlAddress))
                    {
                        var file = File.ReadAllBytes(xmlAddress);
                        var fileString = file.ConvertToString();
                        fileString = fileString.Replace("{{{host}}}",
                            context.Request.Scheme + "://" + context.Request.Host.Value);

                        var fileBytes = Encoding.UTF8.GetBytes(fileString);
                        context.Response.Body.Write(fileBytes, 0, fileBytes.Length);
                    }
                    else
                        StaticLogger.Logger.Warning($"Wsdl file not found. Address: {xmlAddress}.");
                }
                else if (String.IsNullOrEmpty(requestPath) && File.Exists(landingPageAddress))
                    await RedirectToLandingPage();
                else if (_requestPathList.Any() && _requestPathList.Contains(requestPath) && File.Exists(landingPageAddress))
                {
                    string redirectPath = _redirectPathList[_requestPathList.IndexOf(requestPath)];
                    if (String.IsNullOrWhiteSpace(redirectPath))
                        await RedirectToLandingPage();
                    else
                        context.Response.Redirect(redirectPath);
                }
                else
                {
                    if (nodeControlManager.IsProcessingLocked())
                    {
                        StaticLogger.Logger.Debug($"Node incomming Http request is locked");
                        context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsync("service under construction.");
                    }
                    else
                    {
                        currentConnections++;
                        nodeControlManager.IncreaseRequestCount(nodeRequestCounter, "Http");

                        if (stopWatch.IsRunning)
                        {
                            if (stopWatch.ElapsedMilliseconds < SystemSettings.RequestManagerOptions.RampUpTime
                                && currentConnections >= ((SystemSettings.RequestManagerOptions.RampUpRequestCount * stopWatch.ElapsedMilliseconds) / SystemSettings.RequestManagerOptions.RampUpTime))
                            {
                                StaticLogger.Logger.Warning("Request was Rejected.");
                                context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                                context.Response.ContentType = "application/json";
                                await context.Response.WriteAsync("Request was Rejected.");
                            }
                            else if (stopWatch.ElapsedMilliseconds > SystemSettings.RequestManagerOptions.RampUpTime)
                            {
                                stopWatch.Stop();
                                stopWatch.Reset();
                            }
                        }

                        var contentType = context.Request.ContentType;
                        if (!String.IsNullOrWhiteSpace(contentType))
                            context.Response.ContentType = contentType;
                        string outgoingResponse = string.Empty;


                        using (var requestContext = context.CreateRequestContext())
                        {
                            await requestPipeLine.Invoke(requestContext);

                            context.SetHttpContext(requestContext);
                            var requestResponse = requestContext.GetRequestResponse();
                            outgoingResponse = requestResponse.OutComingHttpResponseBody;

                            if (requestResponse?.Module?.RequestModuleApi?.ShowSystemResponseHeaders == true)
                            {
                                requestContext.Response.Headers.TryAdd("RequestId", requestResponse.RequestId);
                                requestContext.Response.Headers.TryAdd("EsbProgressTime", requestResponse.GetProgressedDateTime().ToSafeString());
                                requestContext.Response.Headers.TryAdd("EsbResponseDate", DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));
                            }
                        }

                        var responseContentType = context.Response.ContentType?.ToLower();
                        List<string> acceptableFileTypes = SystemSettings.RequestManagerOptions.AcceptableFileTypes.ToLower().Split(",").ToList();
                        if (!string.IsNullOrEmpty(responseContentType) && acceptableFileTypes.Any(m => m == responseContentType))
                        {
                            var file = Convert.FromBase64String(outgoingResponse);
                            await context.Response.Body.WriteAsync(file, 0, file.Length);
                        }
                        else
                        {
                            //if (string.IsNullOrWhiteSpace(outgoingResponse))
                            //    context.Response.StatusCode = (int)HttpStatusCode.NoContent;

                            var resStream = await new StringContent(outgoingResponse.ToSafeString()).ReadAsStreamAsync();
                            context.Response.ContentLength = resStream.Length;
                            await context.Response.WriteAsync(outgoingResponse.ToSafeString());
                        }

                        currentConnections--;
                        nodeControlManager.DecreaseRequestCount(nodeRequestCounter, "Http");

                    }
                }
            });

            initiateActiveMq.Init();

            Task.Run(() => transactionStorageTemporaryRunner.Run(nodeControlManager.GetNodeKey()));

            QueueManagerService.Init(customConfig, services.GetService<IActiveMqHandlerContainer>(), null/*services.GetService<ILoggerFactory>()*/, nodeControlManager, _configuration);

            if (SystemSettings.RequestManagerOptions.SupportAsyncRequest)
            {
                _requestWorker = services.GetService<IRequestWorker>();
                Task.Run(() => _requestWorker.ExecuteAsync());

            }
            //Task.Run(() => queueRequestWorker.ExecuteAsync());
            RequestManager.ReqLogContext = _context;
            var kafkaConfig = JsonConvert.DeserializeObject<EventBusOptions>(_configuration.GetSection("EventBusOptions").ToJsonWithSafeTime());
            if (kafkaConfig.Enabled)
                Task.Run(async () => { await kafka.Init(_context); });
            if (kafkaConfig.ManagerServiceEnabled)
                EventBusManagerService.Init(customConfig, eventBusManagerContainer, services.GetRequiredService<IEventProcessor>(), null /*services.GetService<ILoggerFactory>()*/, nodeControlManager);

        }

        private async Task InitializeRedisData(IBackendCacheService cacheService)
        {
            var messageList = _context.ResultMessages.AsNoTracking().AsEnumerable()
                .Select(Message.Set).ToList();

            var thirdPartylist = _context.ThirdPartyMsgMappings.Include(e => e.ResultMessage).AsNoTracking().AsEnumerable()
                .Select(ThirdPartyMsgMappingModel.Set).ToList();

            await cacheService.BulkInsertResultMsgByRscodeAsync(messageList);
            await cacheService.BulkInsertResultMsgByTitleAsync(messageList);
            await cacheService.BulkInsertThirdPartyMsgAsync(thirdPartylist);
        }
    }
}
