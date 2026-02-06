//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using ServiceBus.Dashboard.Core.Business.Entities;
using Blazored.SessionStorage;
using DotNet.Extensions.Configuration.Zookeeper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using RestSharp;
using Serilog;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Ui.Models;
using ServiceBus.Dashboard.Api.SharedModel.Security;
using ServiceBus.Dashboard.UI;
using ServiceBus.Dashboard.UI._keenthemes;
//using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Dashboard.UI._keenthemes.libs;
using ServiceBus.Dashboard.UI.Bootstraper;
using ServiceBus.Dashboard.UI.Data;
using ServiceBus.Dashboard.UI.Handlers;
using ServiceBus.Dashboard.UI.Infra;
using ServiceBus.Dashboard.UI.Pages.Auth;
using ServiceBus.JobProvider;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;


var builder = WebApplication.CreateBuilder(args);
bool standalone = args.FirstOrDefault() == "vaset";
//standalone = true;
JObject _appsettings = new JObject();

string _zone = string.Empty;
string appVersion = string.Empty;
if (!standalone)
{
	var environment = builder.Environment;
	//var infraAppsetting = await GetInfraAppSetting(environment.IsDevelopment());
	appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();


	//if (args.Any(s => s.Contains("ESB_Zone")))
	//    _zone = args.FirstOrDefault(s => s.Contains("ESB_Zone")).SplitString("=")[1];
	//else
	//    _zone = Environment.GetEnvironmentVariable("ESB_Zone");

	//var nodeControlManager = new NodeControlManager();
	//   var infraAppSettingHandler = new InfraAppSettingHandler();
	//   _appsettings = infraAppSettingHandler.GetInfraAppSettings(Constants.DashboardUi, appVersion, GetIpAddress(), environment.IsDevelopment());
}


var instance = args.GetInstanceName();

IConfiguration configuration = new ConfigurationBuilder()
							.AddJsonFile("appsettings.json", optional: true)
							//.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
							.AddJsonFile("themesettings.json")
							.AddAllZookeeper(NodeType.DashboardUi.ToString(), instance)
							.AddEnvironmentVariables()
							.Build();
builder.Services.AddSingleton(_ => configuration);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddRazorComponents()
	.AddInteractiveServerComponents();
builder.Services.AddHttpClient();
builder.Services.AddTelerikBlazor();
builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddSingleton<IKTTheme, KTTheme>();
builder.Services.AddSingleton<IBootstrapBase, BootstrapBase>();
builder.Services.AddScoped<ApiInvoker>();
builder.Services.AddScoped<ExternalApiInvoker>();
builder.Services.AddScoped<UITools>();
builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<AuthenticationStateProvider, AuthProvider>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IAccountManagerService, AccountManagerService>();
builder.Services.AddScoped<AccessManager>();
builder.Services.AddJobManager<JobsBootstrapper>();

if (!standalone)
{
	builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(configuration["DashboardApi:BaseUrl"]) });
}


builder.Services.Configure<HubOptions>(options =>
{
	options.MaximumReceiveMessageSize = null; //1024 * 1024; // 1MB or use null
});

//builder.Services.AddAuthorizationCore();

//var serviceProvider = app.ApplicationServices;
//var sss=serviceProvider.get
//var api=await 

// Note: we use custom authentication/authorization logic based on AuthenticationStateProvider (implemented by our AuthProvider.cs).
// and Blazor handled it all by AuthenticationStateProvider but because after .net 8 and on
//  it forces us to sreamline more with ASP.NET pipeline/middleware method so we need a dummy authentication handler to satisfy it.
builder.Services.AddAuthentication("DummyAuthenticationScheme")
	.AddScheme<AuthenticationSchemeOptions, DummyAuthenticationHandler>("DummyAuthenticationScheme", options => { }); ;

builder.Services.AddAuthorizationCore(options =>
{
	options.AddPolicy("SuperFullAccess", policy =>
	{
		policy.RequireAssertion(policy => policy.User.HasClaim("role", "SuperFullAccess"));
	});
	foreach (var item in Permission.GetAll<Permission>())
	{
		if (item.AccessType == AccessType.CRUD)
		{
			options.AddPolicy(item.GetAccessKey(AccessMode.View), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.View), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "Readonly") 
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
			options.AddPolicy(item.GetAccessKey(AccessMode.Create), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.Create), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
			options.AddPolicy(item.GetAccessKey(AccessMode.Edit), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.Edit), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
			options.AddPolicy(item.GetAccessKey(AccessMode.Delete), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.Delete), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
		}
		else if (item.AccessType == AccessType.RU)
		{
			options.AddPolicy(item.GetAccessKey(AccessMode.View), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.View), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "Readonly") 
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
			options.AddPolicy(item.GetAccessKey(AccessMode.Edit), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.Edit), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
		}
		else if (item.AccessType == AccessType.Specific)
		{
			options.AddPolicy(item.GetAccessKey(AccessMode.View), policy =>
			{
				policy.RequireAssertion(policy =>
					policy.User.HasClaim(item.GetAccessKey(AccessMode.View), "true")
					|| policy.User.HasClaim("role", "SuperFullAccess")
				//|| policy.User.HasClaim("role", "FullAccess")
				);
			});
		}
	}
});

var serilogSettings = new ConfigurationBuilder()
				.AddJsonFile("serilogsettings.json", optional: true)
				.Build();
builder.Host.ConfigureLogging((context, logging) =>
{
	logging.ClearProviders();
	if (!OperatingSystem.IsLinux())
	{
		logging.AddConsole();
		logging.AddDebug();
	}
	logging.AddConfiguration(context.Configuration.GetSection("Logging"));
	logging.AddSerilog(new LoggerConfiguration()
				.Destructure.AsScalar<byte[]>()
				.ReadFrom.Configuration(serilogSettings)
				.Enrich.WithThreadId()
				.Enrich.FromLogContext()
				.CreateLogger());
});

if (!standalone)
{
	builder.Services.AddHostedService<LifetimeHostedService>();
	builder.Services.AddMemoryCache();
	QueueConfiguration queueConfiguration = new QueueConfiguration();
	queueConfiguration.Set(configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
	builder.Services.AddSingleton(queueConfiguration);
	builder.Services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
	builder.Services.AddSingleton<IInitiateActiveMq, InitiateActiveMq>();


    var sp = builder.Services.BuildServiceProvider();
    var logger = sp.GetService<ILogger<DnsToIpConvertor>>();
    RedisConfigurations redisConfigurations = new RedisConfigurations();
	redisConfigurations.Set(configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>(), logger);
	builder.Services.AddSingleton(redisConfigurations);
	InfraAndDashboardCacheBootstrapper.WireUp(builder.Services, redisConfigurations);

	//builder.Services.AddSingleton<IJobFactory, SingletonKeyFactory>();
	//builder.Services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();

	builder.Services.AddNodeControlService(configuration);

	builder.Services.AddSingleton<InfraAppSettingHandler>();
	builder.Services.AddSingleton<IAppSettingHandler, InfraAppSettingsHandler>();
}


var app = builder.Build();

KTThemeSettings.init(configuration);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();

//app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapRazorComponents<App>()
	.AddInteractiveServerRenderMode();

if (!standalone)
{
	var nodeControlM = app.Services.GetRequiredService<NodeControlManager>();
	var jobsBootstrapper = app.Services.GetRequiredService<IJobBootstrapper>();
	var initiateActiveMq = app.Services.GetService<IInitiateActiveMq>();
	nodeControlM.InitNode(NodeType.DashboardUi, QueueExecutorZoneManager.Deserialize(_zone), appVersion, configuration.GetSection("NodeControlUnit").Get<NodeControlUnitConfiguration>(), initiateActiveMq);

	jobsBootstrapper.Wireup();

	initiateActiveMq.Init();
}

app.Run();

//static async Task<string> GetInfraAppSetting(bool isDevelopment)
//{
//	try
//	{
//		string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();

//		string _apiUrl = string.Empty;
//		if (isDevelopment)
//			_apiUrl = Environment.GetEnvironmentVariable("ESB_ApiUrl");
//		else
//			_apiUrl = Environment.GetEnvironmentVariable("ESB_ApiUrl", EnvironmentVariableTarget.Machine);

//		var options = new RestClientOptions(_apiUrl);
//		options.MaxTimeout = int.MaxValue;
//		options.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
//		var client = new RestClient(options);
//		var restRequest = new RestRequest("api/ui/getdata", Method.Post);
//		var model = new UiRequest();
//		model.AppVersion = appVersion;
//		model.UserPass = "D@$board@pi:0C613C8D-06CA-4175-B66D-BDD26DA5C5ED";
//		restRequest.AddBody(model.ToJson(), ContentType.Json);
//		restRequest.Timeout = 120000;
//		var data = await client.ExecuteAsync(restRequest);
//		return data.Content;
//	}
//	catch (Exception ex)
//	{
//		Console.WriteLine(ex.Message);
//		throw;
//	}
//}

public class DummyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
	public DummyAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock)
		: base(options, logger, encoder, clock) { }

	protected override Task<AuthenticateResult> HandleAuthenticateAsync()
	{
		var claims = new[] { new Claim(ClaimTypes.Name, "DummyUser") };
		var identity = new ClaimsIdentity(claims, "DummyAuthenticationScheme");
		var principal = new ClaimsPrincipal(identity);
		var ticket = new AuthenticationTicket(principal, "DummyAuthenticationScheme");

		return Task.FromResult(AuthenticateResult.Success(ticket));
	}
}
//var jwtSettings = new
//{
//    JwtKey = "SOME_RANDOM_KEY_DO_NOT_SHARE",
//    JwtEncryptkey = "16CharEncryptkey",
//    JwtAudience = "http://yourdomain.com",
//    JwtIssuer = "http://yourdomain.com"
//};

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//}).AddJwtBearer(options =>
//{
//    var secretkey = Encoding.UTF8.GetBytes(jwtSettings.JwtKey);
//    var encryptionkey = Encoding.UTF8.GetBytes(jwtSettings.JwtEncryptkey);

//    var validationParameters = new TokenValidationParameters
//    {
//        ClockSkew = TimeSpan.Zero, // default: 5 min
//        RequireSignedTokens = true,

//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(secretkey),

//        RequireExpirationTime = true,
//        ValidateLifetime = true,

//        ValidateAudience = true, //default : false
//        ValidAudience = jwtSettings.JwtAudience,

//        ValidateIssuer = true, //default : false
//        ValidIssuer = jwtSettings.JwtIssuer,

//        TokenDecryptionKey = new SymmetricSecurityKey(encryptionkey)
//    };

//    options.RequireHttpsMetadata = false;
//    options.SaveToken = true;
//    options.TokenValidationParameters = validationParameters;
//    options.Events = new JwtBearerEvents
//    {
//        OnAuthenticationFailed = context =>
//        {
//            //var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(JwtBearerEvents));
//            //logger.LogError("Authentication failed.", context.Exception);

//            if (context.Exception != null)
//                throw new Exception("Authentication failed.");

//            return Task.CompletedTask;
//        },
//        OnTokenValidated = async context =>
//        {
//            var signInManager = context.HttpContext.RequestServices.GetRequiredService<SignInManager<User>>();
//            var userRepository = context.HttpContext.RequestServices.GetRequiredService<IAccountService>(); // Service Locator

//            var claimsIdentity = context.Principal.Identity as ClaimsIdentity;
//            if (claimsIdentity.Claims?.Any() != true)
//                context.Fail("This token has no claims.");

//            var securityStamp = claimsIdentity.FindAll(new ClaimsIdentityOptions().SecurityStampClaimType);
//            if (!securityStamp.Any())
//                context.Fail("This token has no secuirty stamp");

//            //Find user and token from database and perform your custom validation
//            //var userId = claimsIdentity.GetUserId<string>();
//            var userId = "1035";
//            var user = await userRepository.GetAccoutAsync(userId);

//            //if (user.SecurityStamp != securityStamp)
//            //    context.Fail("Token secuirty stamp is not valid.");

//            //var validatedUser = await SignInManager.ValidateSecurityStampAsync(context.Principal);
//            //if (validatedUser == null)
//            //    context.Fail("Token secuirty stamp is not valid.");

//            //if (!user.IsActive)
//            //    context.Fail("User is not active.");

//            //await userRepository.UpdateLastLoginDateAsync(user, context.HttpContext.RequestAborted);
//        },
//        OnChallenge = context =>
//        {
//            //var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(JwtBearerEvents));
//            //logger.LogError("OnChallenge error", context.Error, context.ErrorDescription);

//            if (context.AuthenticateFailure != null)
//                throw new Exception("Authenticate failure.");
//            throw new Exception("You are unauthorized to access this resource.");

//            //return Task.CompletedTask;
//        }
//    };
//});

