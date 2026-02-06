using Serilog;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ORMProvider.Dapper.Interfaces;
using ServiceBus.ORMProvider.Dapper;
using ServiceBus.ORMProvider.DbTypes.MySql;
using ServiceBus.ORMProvider.DbTypes.Oracle;
using ServiceBus.ORMProvider.DbTypes.Sql;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ORMProvider.Models;
using ServiceBus.ORMProvider;
using ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Data;
using System.Xml.Linq;
using XmlLoadeFileIntoDB;

public class Program
{
    private static DbConnectionOptions _dbConnectionOptions;

    public static async void Main(string[] args)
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
        //Debugging.Log = Log.Logger;
        try
        {
            //Log.Information("+++++++++++++++++++++++++++++++++++ Starting up ++++++++++++++++++++++++++++++++");
            //Initialize();
            CreateHostBuilder(args).Build().Run();
             var xmlHandler XmlHandler = new XmlHandler() 
            await LoadandAddToDb()


        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "++++++++++++++++++++++++++++++++++++++++ Application start-up failed +++++++++++++++++++++++++++++++++++++");

        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
         .SetBasePath(Directory.GetCurrentDirectory())
         .AddJsonFile("appsettings.json")
         .Build();

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("hostsettings.json", optional: true)
            .AddCommandLine(args)
            .Build();


        return Host.CreateDefaultBuilder(args)
            .UseSerilog()
            .ConfigureWebHostDefaults(webBuilder =>
            {
               // webBuilder.UseStartup<Startup>();
                webBuilder.UseConfiguration(config);
            }).ConfigureServices((hostContext, services) =>
            {
                (var key, var connectionString, var decodPasswordInConnectionsString, var dbType) = GetConnectionString(hostContext, services, configuration);
                

               

                #region Singleton
                DecodeAndRegisterDbConnectionOptions(hostContext, services, key, decodPasswordInConnectionsString);
                QueueConfiguration queueConfiguration = config.GetSection("QueueConfiguration").Get<QueueConfiguration>();
                services.AddSingleton<QueueConfiguration>();

                services.AddSingleton(hostContext.Configuration.GetSection("ContradictionOption").Get<ContradictionOption>());

                services.AddSingleton<SqlHandler>();
                services.AddSingleton<MySqlHandler>();
                services.AddSingleton<OracleHandler>();
                services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
                services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
                services.AddSingleton<IDapperHandler, DapperHandler>();
                services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

              
                var _redisConfigurations = hostContext.Configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>();
                services.AddSingleton(_redisConfigurations);
               

                #endregion

                #region Consumers


                #endregion

                if (dbType.ToUpper() == "ORACLE")
                    DbConnectionBootstrapper.Wireup_Oracle_LoadBalancedPools(_dbConnectionOptions, services);
                else if (dbType.ToUpper() == "SQL")
                    DbConnectionBootstrapper.Wireup_Sql_LoadBalancedPools(_dbConnectionOptions, services);
                else if (dbType.ToUpper() == "MYSQL")
                    DbConnectionBootstrapper.Wireup_MySql_LoadBalancedPools(_dbConnectionOptions, services);
            });
    }

    private static (string key, string connectionString, bool decodPasswordInConnectionsString, string dbType) GetConnectionString(HostBuilderContext hostContext, IServiceCollection services, IConfigurationRoot configuration)
    {
        var connectionString = string.Empty;
        var dbType = configuration.GetValue<string>("DbType");
        if (dbType.ToUpper() == "ORACLE")
            connectionString = configuration.GetConnectionString("OracleWriteConnection");
        else if (dbType.ToUpper() == "SQL")
            connectionString = configuration.GetConnectionString("WriteConnection");

        var decodPasswordInConnectionsString = configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
        if (!decodPasswordInConnectionsString)
            return (string.Empty, connectionString, decodPasswordInConnectionsString, dbType);

        var key = configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");

        var decoder = RegisterAndGetDecoder(services);
        var decodedConnectionString = decoder.Decode(connectionString, key);

        return (key, decodedConnectionString, decodPasswordInConnectionsString, dbType);
    }

    private static ConectionStringDecoderEncoderDecoder RegisterAndGetDecoder(IServiceCollection services)
    {
        services.AddSingleton<IAesCryptography, AesCryptography>();
        var sp = services.BuildServiceProvider();
        var aesCryptography = sp.GetService<IAesCryptography>();
        var logger = sp.GetService<ILogger<ConectionStringDecoderEncoderDecoder>>();
        var decoder = new ConectionStringDecoderEncoderDecoder(aesCryptography, logger);
        services.AddSingleton(decoder);
        return decoder;
    }

    private static void DecodeAndRegisterDbConnectionOptions(HostBuilderContext hostContext, IServiceCollection services, string key, bool decodPasswordInConnectionsString)
    {
        _dbConnectionOptions = hostContext.Configuration.GetSection("DbConnections").Get<DbConnectionOptions>();

        if (!decodPasswordInConnectionsString)
        {
            services.AddSingleton(_dbConnectionOptions);
            return;
        }

        var sp = services.BuildServiceProvider();
        var decoder = sp.GetService<ConectionStringDecoderEncoderDecoder>();
        _dbConnectionOptions.DecodeConnectionStrings(decoder, key);
        services.AddSingleton(_dbConnectionOptions);
    }

    
}