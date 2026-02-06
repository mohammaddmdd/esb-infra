using BTM.ApplicationService.Temp.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Sso;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Infra.Config;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.JobProvider;
using System.Reflection;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM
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
            //services.Configure<Options>(Configuration);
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
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IInitiateActiveMq initiateActiveMq, NodeControlManager nodeControlManager,
            NodeControlUnitConfiguration nodeControlUnitConfiguration, Configs.Options Options,
            ISsoTokensHandler ssoTokensHandler,
			IJobBootstrapper jobsBootstrapper)
        {
			var applicationSettings = Configuration.GetSection("ApplicationSettings").Get<ApplicationSettings>() ?? new();
			ThreadPool.SetMaxThreads(applicationSettings.MaxWorkerThreads.GetValueOrDefault(999999), applicationSettings.MaxCompletionPortThreads.GetValueOrDefault(999999));
			if (applicationSettings.MinWorkerThreads != null || applicationSettings.MinCompletionPortThreads != null)
				ThreadPool.SetMinThreads(applicationSettings.MinWorkerThreads.GetValueOrDefault(10), applicationSettings.MinCompletionPortThreads.GetValueOrDefault(10));

			if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();

            app.UseDeveloperExceptionPage();
            app.UseRouting();
            app.UseCors();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("BTM Application Running!");
                });

                endpoints.MapControllers();
            });

            string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
            nodeControlManager.InitNode(NodeType.Btm, QueueExecutorZoneManager.Deserialize(Options.DispatcherOptions.CurrentZone), appVersion, nodeControlUnitConfiguration, initiateActiveMq);

			jobsBootstrapper.Wireup();

			ObservabilityHelper.SetNodeKey(nodeControlManager.GetNodeKey());

            StaticSsoHandler.Init(ssoTokensHandler, Options.OAuthConfig);

            Task.Run(() => initiateActiveMq.Init());
        }
    }
}
