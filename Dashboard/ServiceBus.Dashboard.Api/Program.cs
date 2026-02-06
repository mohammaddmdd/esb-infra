using Serilog;
using Serilog.Core;
using Serilog.Events;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Reflection;
using DotNet.Extensions.Configuration.Zookeeper;

namespace ServiceBus.Dashboard.Api
{
    public class Program
	{
		static StreamWriter selfLogSW = null;
        //private static JObject _appsettings;

        public static int Main(string[] args)
		{
			try
			{
				var builder = WebApplication.CreateBuilder(args);
				var environment = builder.Environment;

				string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();

				//string _zone = string.Empty;
				//if (args.Any(s => s.Contains("ESB_Zone")))
				//	_zone = args.FirstOrDefault(s => s.Contains("ESB_Zone")).SplitString("=")[1];
				//else
				//	_zone = Environment.GetEnvironmentVariable("ESB_Zone");

				//var nodeControlManager = new NodeControlManager();
				//var infraAppSettingHandler = new InfraAppSettingHandler();
				//_appsettings = infraAppSettingHandler.GetInfraAppSettings(ApiGateway.Core.Business.Constants.DashboardApi, appVersion, GetIpAddress(), environment.IsDevelopment());


				// Log.Information("Starting host");
				CreateHostBuilder(args).Build().Run();
				return 0;
			}
			catch (Exception ex)
			{
				Log.Logger = CreateHostLogger(selfLogSW, args);
				Log.Fatal(ex, "-------------Unable to Create HOST -------------------------");
				return 1;
			}
			finally
			{
				//Log.CloseAndFlush();
				// StaticLogger.Logger.Dispose();
			}
		}

		public static IHostBuilder CreateHostBuilder(string[] args)
		{
			var instance = args.GetInstanceName();

			var config = new ConfigurationBuilder()
						//.SetBasePath(Directory.GetCurrentDirectory())
						//.AddJsonStream(new MemoryStream(System.Text.Encoding.ASCII.GetBytes(_appsettings.ToJson())))
						.AddJsonFile("hostsettings.json", optional: true)
						.AddCommandLine(args)
						.AddAllZookeeper(NodeType.DashboardApi.ToString(), instance)
						.AddEnvironmentVariables()
						.Build();

            return Host.CreateDefaultBuilder(args)
				 //.UseSerilog(CreateLogger())
				 .ConfigureLogging((context, logging) =>
				 {
					 logging.ClearProviders();
					 if (!OperatingSystem.IsLinux())
					 {
						 logging.AddConsole();
						 logging.AddDebug();
					 }
					 logging.AddConfiguration(context.Configuration.GetSection("Logging"));
					 logging.AddSerilog(CreateLogger());
				 })
				.UseDefaultServiceProvider((context, options) =>
				{
					options.ValidateScopes = context.HostingEnvironment.IsDevelopment();
				})
				.ConfigureAppConfiguration(cfg =>
				 {
					 //cfg.Sources.Clear();
					 cfg
					 //.AddJsonStream(new MemoryStream(System.Text.Encoding.ASCII.GetBytes(_appsettings.ToJson())));
					 .AddAllZookeeper(NodeType.DashboardApi.ToString(), instance)
					 .AddEnvironmentVariables();
				 })
				.ConfigureWebHostDefaults(webBuilder =>
				{
                    SetRequestManagerOptions(config);
                    webBuilder.UseConfiguration(config);
					webBuilder.UseIISIntegration();
					webBuilder.UseStartup<Startup>();

				}).ConfigureServices(services =>
				{
					services.AddNodeControlService(config);
				});
		}


		//private static Logger CreateLogger()
		//{
		//    var serilogSettings = new ConfigurationBuilder()
		//        .AddJsonFile("serilogsettings.json", optional: true)
		//        .Build();
		//    var configs = new LoggerConfiguration()
		//        .Destructure.AsScalar<byte[]>()
		//        .Destructure.With(new SensitiveDataDestructuringPolicy(new LogOptions()))
		//        .ReadFrom.Configuration(serilogSettings)
		//        .Enrich.WithThreadId()
		//        .Enrich.FromLogContext()
		//        .WriteTo.Console(LogEventLevel.Debug)
		//        .CreateLogger();
		//    StaticLogger.Logger = configs;
		//    return configs;
		//}

		private static void SetRequestManagerOptions(IConfigurationRoot configuration)
		{
			//SystemSettings.RequestManagerOptions.LoadMediatorsFromDB = configuration.GetSection(nameof(MediatorsSettingOption))
			//														   .GetValue<bool>(nameof(MediatorsSettingOption.LoadMediatorsFromDB));
			SystemSettings.RequestManagerOptions.DbType = configuration.GetSection(nameof(RequestManagerOptions))
																	   .GetValue<string>(nameof(RequestManagerOptions.DbType));
		}

		private static Logger CreateLogger()
		{
			var serilogSettings = new ConfigurationBuilder()
				.AddJsonFile("serilogsettings.json", optional: true)
				.Build();
			var configs = new LoggerConfiguration()
				.Destructure.AsScalar<byte[]>()
				.ReadFrom.Configuration(serilogSettings)
				.Enrich.WithThreadId()
				.Enrich.FromLogContext()
				.CreateLogger();
			StaticLogger.Logger = configs;
			Log.Logger = configs;
			return configs;
		}

		private static Logger CreateHostLogger(StreamWriter selfLogSW, string[] args)
		{
			var instance = args.GetInstanceName();

			var settings = new ConfigurationBuilder()
				//.AddJsonStream(new MemoryStream(System.Text.Encoding.ASCII.GetBytes(_appsettings.ToJson())))
				.AddAllZookeeper(NodeType.DashboardApi.ToString(), instance)
				.AddEnvironmentVariables()
				//.AddJsonFile("appsettings.json", optional: true)
				.Build();
			var serilogSettings = new ConfigurationBuilder()
				.AddJsonFile("serilogsettings.json", optional: true)
				.Build();
			var internalLoggerFileDir = settings.GetSection("InternalLoggerFileDir").Value;

			internalLoggerFileDir = string.IsNullOrWhiteSpace(internalLoggerFileDir) ?
				AppDomain.CurrentDomain.BaseDirectory : (internalLoggerFileDir.EndsWith("\\") ?
					internalLoggerFileDir : internalLoggerFileDir + "\\");

			internalLoggerFileDir += "InternalLoggerFile" + Guid.NewGuid() + ".txt";

			selfLogSW = !File.Exists(internalLoggerFileDir)
				? File.CreateText(internalLoggerFileDir)
				: new StreamWriter(internalLoggerFileDir, true);
			Serilog.Debugging.SelfLog.Enable(TextWriter.Synchronized(selfLogSW));
			var configs = new LoggerConfiguration()
				.Destructure.AsScalar<byte[]>()
				.Destructure.With(new SensitiveDataDestructuringPolicy(new LogOptions()))
				.ReadFrom.Configuration(serilogSettings)
				.Enrich.WithThreadId()
				.Enrich.FromLogContext()
				.WriteTo.Console(LogEventLevel.Debug)
				.CreateLogger();
			return configs;
		}
	}
}