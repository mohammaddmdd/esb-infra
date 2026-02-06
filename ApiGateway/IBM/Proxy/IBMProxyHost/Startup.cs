using System.Reflection;
using IBMProxy.Jobs.Core;
using IBMProxy.Jobs.ESB;
using IBMProxy.Queues.HelperHandlers;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace IBMProxyHost
{
    public class Startup
	{
		string _zone = string.Empty;

		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public IConfiguration Configuration { get; }

		public void ConfigureServices(IServiceCollection services)
		{
			services.AddControllers();
			services.AddMemoryCache();
			services.AddCors(options =>
			{
				options.AddPolicy("AllowOrigin", builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
			});
		}

		public void Configure(IApplicationBuilder app, IWebHostEnvironment env,  NodeControlManager nodeControlManager,
			NodeControlUnitConfiguration nodeControlUnitConfiguration, IHandlerFinder handlerFinder, IInitiateActiveMq initiateActive,
			ESBManagerJob esbJob, CoreManagerJob coreJob)
		{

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
					await context.Response.WriteAsync("IBMProxy Application Running!!!");
				});
				endpoints.MapControllers();
			});

			string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
			nodeControlManager.InitNode(NodeType.IBMProxy, QueueExecutorZoneManager.Deserialize(_zone), appVersion, nodeControlUnitConfiguration, initiateActive);
			
			if(nodeControlUnitConfiguration.AnalyticsLogEnabled)
				initiateActive.Init();


			handlerFinder.Bootstrap();

			var esbToken = new CancellationToken();
			Task.Run(() =>
			{
				esbJob?.StartAsync(esbToken);
			});

			var coreToken = new CancellationToken();
			Task.Run(() =>
			{
				coreJob?.StartAsync(coreToken);
			});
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
