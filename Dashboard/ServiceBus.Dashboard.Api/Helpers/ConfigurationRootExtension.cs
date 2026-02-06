using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using ServiceBus.ApiGateway.Core.Business;

namespace ServiceBus.Dashboard.Api.Helpers
{
    internal static class ConfigurationRootExtension
    {
        public static CustomConfigurationRoot CreateCustomConfig(this IConfigurationRoot configuration,
            ConectionStringDecoderEncoderDecoder decoder, bool decodeConnectionString)
        {
            var dbType = configuration.GetSection("RequestManagerOptions").GetValue<string>("DbType");
            if (string.IsNullOrWhiteSpace(dbType))
            {
                StaticLogger.Logger.Error("DbType not found. set to default SQL.");
                dbType = "SQL";
            }

            var config = new CustomConfigurationRoot() {
                DbType = dbType,
                CommandTimeout = configuration.GetSection("GeneralOptions").GetValue<int>("CommandTimeout"),
                HistoryOptions = configuration.GetSection("HistoryOptions").Get<HistoryOptions>()
            };

            config.ConnectionString = GetConnectionString(configuration, decoder, decodeConnectionString);
            return config;
        }

        public static string GetConnectionString(IConfigurationRoot configuration,
            ConectionStringDecoderEncoderDecoder decoder, bool decodeConnectionString)
        {
            var key = configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
            var dbType = configuration.GetSection("RequestManagerOptions").GetValue<string>("DbType");
            if (string.IsNullOrWhiteSpace(dbType))
            {
                StaticLogger.Logger.Error("DbType not found. set to default SQL.");
                dbType = "SQL";
            }

            string connectionString = "";
            switch (dbType.ToUpper())
            {
                case "SQL":
                    connectionString = configuration.GetConnectionString("ServiceBusContext");
                    break;
                case "ORACLE":
                    connectionString = configuration.GetConnectionString("OracleConnectionString");
                    break;
                default:
                    throw new ApplicationException("InvalidDbTypeInConfig");
            }

            if (decodeConnectionString)
                connectionString = decoder.Decode(connectionString, key);

            return connectionString;
        }
    }
}
