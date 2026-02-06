using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ServiceBus.ApiGateway.BTS.Config;
using ServiceBus.ApiGateway.BTS.Middleware;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Infra.Config;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.JobProvider;
using System.Globalization;
using System.Reflection;

namespace ServiceBus.ApiGateway.BTS
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            //todo: temp
            //services.Configure<ServiceBus.ApiGateway.BTM.Configs.Options>(Configuration);
            //Bootstrapper.SetOptions(services, Configuration);

            services.AddControllers().AddJsonOptions(jsonOptions =>
            {
                jsonOptions.JsonSerializerOptions.PropertyNamingPolicy = null;
            }).AddNewtonsoftJson(options =>
                  options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            );
            services.AddCors(options =>
            {
                options.AddPolicy("AllowOrigin", builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            services.AddHttpContextAccessor();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IInitiateActiveMq initiateActiveMq, NodeControlManager nodeControlManager,
            NodeControlUnitConfiguration nodeControlUnitConfiguration, BTM.Configs.Options Options, IJobBootstrapper jobsBootstrapper)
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
                if (context.Request.Headers.TryGetValue("RequestId", out var requestId))
                    using (Serilog.Context.LogContext.PushProperty("ReqId", $"{requestId}"))
                        await next.Invoke();
                else
                    await next.Invoke();
            });

            app.UseRouting();
            app.UseCors();
            app.UseRequestControl();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("BTS Application Running!");
                });

                endpoints.MapControllers();
            });


            string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
            nodeControlManager.InitNode(NodeType.Bts, QueueExecutorZoneManager.Deserialize(Options.DispatcherOptions.CurrentZone), appVersion, nodeControlUnitConfiguration, initiateActiveMq);
            initiateActiveMq.Init();

			jobsBootstrapper.Wireup();

			ObservabilityHelper.SetNodeKey(nodeControlManager.GetNodeKey());
        }
    }
}
