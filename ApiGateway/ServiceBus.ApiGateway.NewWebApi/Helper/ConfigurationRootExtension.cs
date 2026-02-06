using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using ServiceBus.ApiGateway.Core.Business;

namespace ServiceBus.ApiGateway.NewWebApi.Helper
{
    internal static class ConfigurationRootExtension
    {
        public static CustomConfigurationRoot CreateCustomConfig(this IConfiguration configuration,
            ConectionStringDecoderEncoderDecoder decoder)
        {
            var key = configuration.GetSection("ConnectionStrings").GetValue<string>("Seed"); 
            
            var dbType = configuration.GetSection("RequestManagerOptions").GetValue<string>("DbType");
            if (string.IsNullOrWhiteSpace(dbType))
            {
                StaticLogger.Logger.Error("DbType not found. set to default SQL.");
                dbType = "SQL";
            }

            var config = new CustomConfigurationRoot() { DbType = dbType };
            switch (dbType.ToUpper())
            {
                case "SQL":
                    var connectionString = configuration.GetConnectionString("ServiceBusContext");
                    if (decoder != null)
                    {
                        config.ConnectionString = decoder.Decode(connectionString, key);
                    }
                    else
                    {
                        config.ConnectionString = connectionString;
                    }
                    break;
                case "ORACLE":
                    var oracleConnectionString = configuration.GetConnectionString("OracleConnectionString");
                    var commandTimeout = configuration.GetSection("RequestManagerOptions").GetValue<int>("CommandTimeout");
                    config.CommandTimeout = commandTimeout;

                    if (decoder != null)
                    {
                        config.ConnectionString = decoder.Decode(oracleConnectionString, key);
                    }
                    else
                    {
                        config.ConnectionString = oracleConnectionString;//todo: test
                    }
                    break;
                default:
                    throw new ApplicationException("InvalidDbTypeInConfig");
            }

            return config;
        }
    }
}
