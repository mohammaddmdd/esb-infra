using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ProxyApi.Bootstraper;
using ProxyApi.Helper;
using ProxyApi.Workers;
using Serilog;
using Serilog.Extensions.Hosting;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Infra.Config;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.JobProvider;

namespace ProxyApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {           
            services.AddControllers();
            services.AddCors(options =>
            {
                options.AddPolicy("AllowOrigin", builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IInitiateActiveMq initiateActive, NodeControlManager nodeControlManager,
            NodeControlUnitConfiguration nodeControlUnitConfiguration, RRMConfiguration rRMConfiguration, IJobBootstrapper jobsBootstrapper)
        {
			var applicationSettings = Configuration.GetSection("ApplicationSettings").Get<ApplicationSettings>() ?? new();
			ThreadPool.SetMaxThreads(applicationSettings.MaxWorkerThreads.GetValueOrDefault(999999), applicationSettings.MaxCompletionPortThreads.GetValueOrDefault(999999));
			if (applicationSettings.MinWorkerThreads != null || applicationSettings.MinCompletionPortThreads != null)
				ThreadPool.SetMinThreads(applicationSettings.MinWorkerThreads.GetValueOrDefault(10), applicationSettings.MinCompletionPortThreads.GetValueOrDefault(10));

			if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.Use(async (context, next) =>
            {
                CalculateRequestId(context);
                await next();
            });
            app.UseRouting();
            app.UseCors();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Proxy Application Running!!!");
                });
                endpoints.MapControllers();
            });

            //CurrentIp.Ip = ExtensionMethods.GetMyIp();

            string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
            nodeControlManager.InitNode(NodeType.Proxy, QueueExecutorZoneManager.Deserialize(rRMConfiguration.CurrentZone), appVersion, nodeControlUnitConfiguration, initiateActive);
            initiateActive.Init();
			jobsBootstrapper.Wireup();

			ObservabilityHelper.SetNodeKey(nodeControlManager.GetNodeKey());
		}

        private void CalculateRequestId(HttpContext context)
        {
            if (context.Request.Headers.All(e => e.Key != "RequestGUID") && !IsGuid(context.Request.Headers["RequestGUID"]))
                context.Request.Headers.Add(RequestIdentifier.HeaderKey, new[] { RequestIdentifier.GenerateId() });
            else if (context.Request.Headers["RequestGUID"] == "" && !IsGuid(context.Request.Headers["RequestGUID"]))
                context.Request.Headers[RequestIdentifier.HeaderKey] = RequestIdentifier.GenerateId();
        }
        private bool IsGuid(string value)
        {
            return Guid.TryParse(value, out _);
        }
    }
}
