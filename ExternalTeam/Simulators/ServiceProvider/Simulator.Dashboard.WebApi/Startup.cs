using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Simulator.DbLayer.EF.Infrastructure;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Identity;
using Simulator.Business;
using Simulator.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Simulator.DbLayer.EF.Repository;
using Simulator.Shared.Helpers;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models.ContextModels;
using Simulator.Dashboard.WebApi.Extensions;
using Microsoft.AspNetCore.Http;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Simulator.ORMProvider.DbTypes.Sql;
using Simulator.ORMProvider.Models;
using Simulator.ORMProvider;
using Simulator.ORMProvider.Dapper;
using Simulator.Infrastructure;

namespace Simulator.Dashboard.WebApi
{
	public class Startup
	{
		public Startup(IConfiguration configuration, IWebHostEnvironment env)
		{
			Configuration = configuration;
			var builder = new ConfigurationBuilder()
				.SetBasePath(env.ContentRootPath)
				.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
				.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);


			builder.AddEnvironmentVariables();
			Configuration = builder.Build();
		}

		public IConfiguration Configuration { get; }

		// This method gets called by the runtime. Use this method to add services to the container.
		public void ConfigureServices(IServiceCollection services)
		{
			services.Configure<JwtAuthentication>(options => Configuration.GetSection("JwtAuthentication").Bind(options));

			services.AddDbContext<SimulatorDbContext>(options =>
			{
				options.UseSqlServer(Configuration.GetConnectionString("SimulatorDb"), c => c.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
			});

			services.AddControllers().AddNewtonsoftJson();
			services.AddSwaggerGen(c =>
			{
				c.SwaggerDoc("v1", new OpenApiInfo() { Title = "RestApis.Default", Version = "v1" });
			});
			// services.AddCors();
			/*services.AddCors(o => o.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            }));*/
			services.AddCors(
				options =>

			options.AddPolicy(
				"EnableCORS",
				builder =>
				{
					builder.AllowAnyOrigin()
					   .AllowAnyMethod()
					   .AllowAnyHeader();
				}
				)
			);
			services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<SimulatorDbContext>();
			services.Configure<IdentityOptions>(c =>
			{
				c.Password.RequireDigit = false;
				c.Password.RequireLowercase = false;
				c.Password.RequireNonAlphanumeric = false;
				c.Password.RequireUppercase = false;
				c.Password.RequiredLength = 3;
			});

			services.PostConfigure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme,
				opt =>
				{
					//configure your other properties
					opt.LoginPath = "/Simulatorapi/Auth/Login";
				}
				);
			services.AddAuthentication("CookieAuthentication")
			.AddCookie("CookieAuthentication", config =>
			{
				config.Cookie.Name = "UserLoginCookie";
				//config.LoginPath = "/Simulatorapi/Account/Login";
			});
			services.AddSingleton<IAppBuilder, AppBuilder>();
			services.AddScoped<IModuleRepository, ModuleRepository>();
			services.AddScoped<IModuleApiRepository, ModuleApiRepository>();
			services.AddScoped<IScenarioRepository, ScenarioRepository>();
			services.AddScoped<IConditionRepository, ConditionRepository>();
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddScoped<IAreaRepository, AreaRepository>();
			services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
			services.AddScoped<ITemplateRepository, TemplateRepository>();

            services.AddScoped<IModuleBusiness, ModuleBusiness>();
            services.AddScoped<IModuleApiBusiness, ModuleApiBusiness>();
            services.AddScoped<IScenarioBusiness, ScenarioBusiness>();
            services.AddScoped<IConditionBusiness, ConditionBusiness>();
            services.AddScoped<IUserBusiness, UserBusiness>();
            services.AddScoped<IAreaBusiness, AreaBusiness>();
            services.AddScoped<IApiKeyBusiness, ApiKeyBusiness>();
            services.AddScoped<IHarimBusiness, HarimBusiness>();
            services.AddScoped<ISahandBusiness, SahandBusiness>();            
            services.AddScoped<ITemplateBusiness, TemplateBusiness>();
            services.AddScoped<IConditionHelper, ConditionHelper>();
            services.AddScoped<IRequestHelper, RequestHelper>();
            services.AddScoped<IResponseHelper, ResponseHelper>();
            services.AddScoped<IRequestManager, RequestManager>();
            services.AddSingleton(new QueueConfiguration());
            services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();

			services.AddScoped<IMemoryCacheManager, MemoryCacheManager>();

            services.AddSingleton<SqlHandler>();
            services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
            services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
            services.AddSingleton<IDapperHandler, DapperHandler>();
            services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            services.AddSingleton<IHarimHandler, HarimHandler>();
            services.AddSingleton<IManaHandler, ManaHandler>();
            services.AddSingleton<ISahandHandler, SahandHandler>();
            services.AddSingleton<IAuthenticationHandler, AuthenticationHandler>();
            services.AddSingleton<ISwitchTripleDesCryptography, SwitchTripleDesCryptography>();


			services.AddMemoryCache();

			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
				.AddJwtBearer(options =>
				{
					options.TokenValidationParameters = new TokenValidationParameters
					{
						ValidateIssuerSigningKey = true,
						IssuerSigningKey = new SymmetricSecurityKey(Configuration["JwtAuthentication:SecurityKey"].ConvertToBytes()),
						ValidateIssuer = false,
						ValidateAudience = false,
					};
				});

			services.Configure<IISServerOptions>(options =>
			{
				options.AllowSynchronousIO = true;
			});
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IAppBuilder appBuilder)
		{

			app.UseStaticFiles();
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
				app.UseSwagger();
				app.UseSwaggerUI(c =>
				{
					c.SwaggerEndpoint("/swagger/v1/swagger.json", "RestApis.Default");
				});
			}
			app.UseCors("EnableCORS");
			//app.UseCors("AllowAll")
			//app.UseCors(opt => opt
			//.WithOrigins(new string[] { "http://localhost:4200/" })
			//.AllowAnyHeader()
			//.AllowAnyMethod()
			//.AllowCredentials()
			//);
			app.UseHttpsRedirection();
			app.UseRouting();

			app.UseAuthentication();

			app.UseAuthorization();


			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllers();
			});

			var configuration = new ConfigurationBuilder()
			   .AddJsonFile("appsettings.json", false, false)
			   .Build();

			if (Configuration.ToBool("UseCache"))
				appBuilder.UseCache();

			appBuilder.UseRouting();
			var requestPipeLine = appBuilder.Build();

			app.Run(async context=>
			{
				CalculateRequestId(context);
				var outgoingResponse = string.Empty;
				using (var requestContext = await context.CreateRequestContext())
				{
					await requestPipeLine.Invoke(requestContext);
					await context.SetHttpContext(requestContext);
					outgoingResponse = requestContext.Response.Body.ConvertToString();
				}
				context.Response.WriteAsync(outgoingResponse);

			});

			//app.Use(async (context, next) =>
			//{
			//    CalculateRequestId(context);

			//    var outgoingResponse = string.Empty;

			//    using (var requestContext = await context.CreateRequestContext())
			//    {
			//        await appBuilder.Build().Invoke(requestContext);

			//        await context.SetHttpContext(requestContext);

			//        outgoingResponse = requestContext.Response.Body.ConvertToString();
			//    }
			//    context.Response.WriteAsync(outgoingResponse);
			//    await next(context);
			//});

			QueueRequestManager.HandleQueueMessage(configuration, app.ApplicationServices.GetService<IActiveMqDynamicHandler>(), appBuilder);
		}

		private void CalculateRequestId(HttpContext context)
		{
			if (context.Request.Headers.All(e => e.Key != "ESBRequestGUID") && !IsGuid(context.Request.Headers["ESBRequestGUID"]))
				context.Request.Headers.Add(SimulatedRequestIdentifier.HeaderKey, new[] { SimulatedRequestIdentifier.GenerateId() });
			else if (context.Request.Headers["ESBRequestGUID"] == "" && !IsGuid(context.Request.Headers["ESBRequestGUID"]))
				context.Request.Headers[SimulatedRequestIdentifier.HeaderKey] = SimulatedRequestIdentifier.GenerateId();
		}

		private bool IsGuid(string value)
		{
			return Guid.TryParse(value, out _);
		}
	}
}