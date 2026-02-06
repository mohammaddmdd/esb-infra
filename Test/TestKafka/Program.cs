
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using TestKafka.Controllers;

namespace TestKafka
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //builder.Services.AddSingleton<ILoggerFactory>();
            builder.Configuration.AddJsonFile("appsettings.json", false, false);

            var cgrf = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, false)
                .Build();

            var tt = cgrf.GetSection("EventBusOptions").Get<EventBusOptions>();

            builder.Services.AddSingleton(typeof(EventBusOptions), tt);

            var zipkinOptions = cgrf.GetSection("ZipkinOptions").Get<ZipkinOptions>();
            builder.Services.AddSingleton(typeof(ZipkinOptions), zipkinOptions);

            var schemaRegistryOptions = cgrf.GetSection("SchemaRegistryOptions").Get<SchemaRegistryOptions>();
            builder.Services.AddSingleton(typeof(SchemaRegistryOptions), schemaRegistryOptions);

            builder.Services.AddSingleton<IEventBusHandler<string>, KafkaHandler<string>>();
            builder.Services.AddSingleton<IEventBusHandler<ChildMessage>, KafkaHandler<ChildMessage>>();


            builder.WebHost.UseConfiguration(cgrf);
            builder.Host.ConfigureLogging((context, logging) =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
                logging.AddConfiguration(context.Configuration.GetSection("Logging"));
                //logging.AddSerilog(CreateLogger());

            });


            // Add services to the container.

            builder.Services.AddControllers();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
        //private static Logger CreateLogger()
        //{
        //    var serilogSettings = new ConfigurationBuilder()
        //        .AddJsonFile("serilogsettings.json", optional: true)
        //        .Build();
        //    var configs = new LoggerConfiguration()
        //        .Destructure.AsScalar<byte[]>()
        //        .ReadFrom.Configuration(serilogSettings)
        //        .Enrich.WithThreadId()
        //        .Enrich.FromLogContext()
        //        //.Enrich.WithClientId(_httpContextAccessor)
        //        //.Enrich.WithRequestId()
        //        //.Enrich.WithRemoveExtraProperty()
        //        .CreateLogger();
        //    Log.Logger = configs;
        //    return configs;
        //}
    }
}