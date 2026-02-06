using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper;
using ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles;
using SharedLibrary_Temp;
using System.Threading;
using BTM.ApplicationService.Temp.Business;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.QueueProvider;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services.Commands.Queue;
using ServiceBus.ApiGateway.BTS.QueueProvider.ActiveMQ;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.GeneralModels;
using BTM.Domain.Transactions.Repositories;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Persistense.Transactions;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.QueueProvider.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace ServiceBus.ApiGateway.BTS.Config
{
    public class Bootstrapper
    {
        private static string _writeConnectionString;
        private static string _readConnectionString;
        private static string _archiveConnectionString;
        private static string _oracleWriteConnectionString;
        private static string _sqlArchiveConnectionString;

        public static void SetConnectionString(
            string writeConnectionString,
            string readConnectionString,
            string archiveConnectionString,
            string oracleWriteConnectionString,
            string sqlArchiveConnectionString)
        {
            _writeConnectionString = writeConnectionString;
            _readConnectionString = readConnectionString;
            _archiveConnectionString = archiveConnectionString;
            _oracleWriteConnectionString = oracleWriteConnectionString;
            _sqlArchiveConnectionString = sqlArchiveConnectionString;

		}

        public static void Wireup(IServiceCollection services, string _dbType, IConfiguration appsettings)
        {
            SemaphorSlimHelper.Trigger = new SemaphoreSlim(1, 1);

            services.AddScoped( _ =>  new ArchiveContext(_archiveConnectionString));

            string dbType = _dbType?.ToUpper();
            if (dbType.ToUpper() == "SQL")
            {            //todo: rmove after btm refactor
                TransactionsContext.SetConnectionString(_writeConnectionString, appsettings);
                //------------
                services.AddScoped(_ => new QueryContext(_readConnectionString));
                services.AddScoped(_ => new TransactionsContext(_writeConnectionString, null));
				services.AddScoped(_ => new ArchiveSqlContext(_sqlArchiveConnectionString, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/));

			}
			else if (dbType.ToUpper() == "ORACLE")
            {
                //todo: rmove after btm refactor
                TransactionsContext.SetConnectionString(_oracleWriteConnectionString, appsettings);
                //------------
                services.AddScoped(_ => new QueryContext(_oracleWriteConnectionString));
                services.AddScoped(_ => new TransactionsContext(_oracleWriteConnectionString, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/));
                services.AddScoped(_ => new ArchiveSqlContext(_sqlArchiveConnectionString, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/));

            }

            services.AddScoped<IMapper, GenericMapper>();
            services.AddAutoMapper(typeof(TransactionsMappingProfile));

            services.Scan(scan => 
                scan
                .FromAssembliesOf(typeof(ITransactionQueryReposity), typeof(TransactionQueryReposity))
                .AddClasses()
                .AsMatchingInterface()
                .WithLifetime(ServiceLifetime.Scoped));

            services.Scan(scan =>
                scan
                .FromAssembliesOf(typeof(ITransactionCommandRepository), typeof(TransactionCommandRepository))
                .AddClasses()
                .AsMatchingInterface()
                .WithLifetime(ServiceLifetime.Scoped));


            services.Scan(scan =>
                scan
                .FromAssembliesOf(typeof(ITransactionCommandServices), typeof(TransactionCommandServices))
                .AddClasses()
                .AsMatchingInterface()
                .WithLifetime(ServiceLifetime.Scoped));

            services.AddScoped<ITransactionQueueHandler, TransactionQueueHandler>();

            //todo: all activeMQ dependencies should collect in appropriate component and wireup should be throgh one bootstrapper file
            //services.AddSingleton<IActiveMQInternalHandler, ActiveMQueueInternalHandler>();
            services.AddSingleton<IActiveMqHandler, ActiveMqHandler>();

            //todo: temp

            services.AddSingleton<IGeneralReverseManager, GeneralReverseManager>();
            services.AddSingleton<IRequestManager, RequestManager>();
            services.AddSingleton<IReverseHandler, ReverseHandler>();
            services.AddSingleton<BTM.InterFace.IHttpClientFactory, BTM.GeneralModels.HttpClientFactory>();
            services.AddSingleton<IProcessReverseResponse, ProcessReverseResponse>();
            services.AddSingleton<IProcessInquiryResponse, ProcessInquiryResponse>();
        }

        public static void SetOptions(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<Options>(configuration);

        }
    }
}
