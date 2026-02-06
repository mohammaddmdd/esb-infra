using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;
using ServiceBus.ApiGateway.Core.Business.Interfaces.RequestHandlers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.DB;
using ServiceBus.ApiGateway.ExternalRequestHandler.Ftp;
using ServiceBus.ApiGateway.ExternalRequestHandler.Http;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Kafka;
using ServiceBus.ApiGateway.ExternalRequestHandler.Mail;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using ServiceBus.ApiGateway.ExternalRequestHandler.RequestHandlers;
using ServiceBus.ApiGateway.ExternalRequestHandler.Sftp;
using ServiceBus.ORMProvider.Dapper.Interfaces;
using ServiceBus.ORMProvider.Dapper;
using ServiceBus.ORMProvider.DbTypes.MySql;
using ServiceBus.ORMProvider.DbTypes.Oracle;
using ServiceBus.ORMProvider.DbTypes.Sql;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ORMProvider.Models;
using ServiceBus.ORMProvider;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Bootstrappers
{
    public class Bootstrapper
    {
        public static void Wireup_ExtrnalRequestHandler(HostBuilderContext hostContext, IServiceCollection services, IConfiguration _configuration)
        {
            var _rRMConfiguration = new RRMConfiguration();
            _rRMConfiguration.Set(_configuration.GetSection("RRMConfiguration").Get<RRMConfiguration>());
            services.AddSingleton(_rRMConfiguration);

            var _ftpConnectionOptions = new FtpConnectionOptions();
            _ftpConnectionOptions.Set(_configuration.GetSection("FtpConnections").Get<FtpConnectionOptions>());
            services.AddSingleton(_ftpConnectionOptions);

            var _sftpConnectionOptions = new SftpConnectionOptions();
            _sftpConnectionOptions.Set(_configuration.GetSection("SftpConnections").Get<SftpConnectionOptions>());
            services.AddSingleton(_sftpConnectionOptions);

            var _mailConnectionOptions = new MailConnectionOptions();
            _mailConnectionOptions.Set(_configuration.GetSection("MailConnections").Get<MailConnectionOptions>());
            services.AddSingleton(_mailConnectionOptions);

            var _eventBusOptions = new EventBusOptions();
            _eventBusOptions.Set(_configuration.GetSection("EventBusOptions").Get<EventBusOptions>());
            services.AddSingleton(_eventBusOptions);

            var _jsonConvertConfigs = new JsonConvertConfigs();
            _jsonConvertConfigs.Set(_configuration.GetSection("JsonConvertConfigs").Get<JsonConvertConfigs>());
            services.AddSingleton(_jsonConvertConfigs);

            var _incomingQFilter = new IncomingQFilter();
            _incomingQFilter.Set(_configuration.GetSection("IncomingQFilter").Get<IncomingQFilter>());
            services.AddSingleton(_incomingQFilter);

            var _queueConfiguration = new QueueConfiguration();
            _queueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
            services.AddSingleton(_queueConfiguration);

            var _schemaRegistryOptions = new SchemaRegistryOptions();
            _schemaRegistryOptions.Set(_configuration.GetSection("SchemaRegistryOptions").Get<SchemaRegistryOptions>());
            services.AddSingleton(_schemaRegistryOptions);

            var _zipkinOptions = new ZipkinOptions();
            _zipkinOptions.Set(_configuration.GetSection("ZipkinOptions").Get<ZipkinOptions>());
            services.AddSingleton(_zipkinOptions);

            services.AddSingleton<IHttpRequestHandler, HttpRequestHandler>();
            services.AddSingleton<HttpClientFactoryWithSocketsHttpHandlerSetting>();
            services.AddSingleton<HttpClientFactoryByThumbPrint>();
            services.AddSingleton<HttpClientFactoryWithoutCookie>();
            services.AddSingleton<HttpClientFactoryByThumbPrintWithoutCookie>();
            services.AddSingleton<IHttpClientServiceResolver, HttpClientServiceResolver>();
            services.AddSingleton<IFtpWebRequestFactory, FtpWebRequestFactory>();
            services.AddSingleton<IFtpRequestHandler, FtpRequestHandler>();
            services.AddSingleton<ISftpRequestFactory, SftpRequestFactory>();
            services.AddSingleton<ISftpRequestHandler, SftpRequestHandler>();
            services.AddSingleton<IMailRequestHandler, MailRequestHandler>();
            services.AddSingleton<IMailRequestFactory, MailRequestFactory>();
            services.AddSingleton<IQueueRequestHandler, QueueRequestHandler>();
            services.AddSingleton<IDbRequestHandler, DbRequestHandler>();
            services.AddSingleton<IKafkaRequestHandler, KafkaRequestHandler>();
            services.AddSingleton<IActiveMqHandler, ActiveMqHandler>();
            services.AddSingleton<IRequestHandler, RequestHandler>();
            services.AddSingleton<IActiveMQExternalHandler, ActiveMQueueExternalHandler>();
            services.AddSingleton<IActiveMqExternalCommon, ActiveMqExternalCommon>();
            services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
            services.AddSingleton<IEventBusHandler<string>, KafkaHandler<string>>();
            services.AddSingleton<IActiveMqListenToQueue, ActiveMqListenToQueue>();
            services.AddSingleton<SqlHandler>();
            services.AddSingleton<MySqlHandler>();
            services.AddSingleton<OracleHandler>();
            services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
            services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
            services.AddSingleton<IDapperHandler, DapperHandler>();
            services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            services.AddSingleton<EncoderDecoderHandler>();
            services.AddMemoryCache();

            CurrentIp.Ip = Core.Business.Mediator.ExtensionMethods.GetMyIp();

        }
    }
}