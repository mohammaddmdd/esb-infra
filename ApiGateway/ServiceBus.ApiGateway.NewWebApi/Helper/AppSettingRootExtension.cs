using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using ServiceBus.ApiGateway.Core.Business;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Entities;
using SharedLibrary_Temp;

namespace ServiceBus.ApiGateway.NewWebApi.Helper
{
    internal static class AppSettingRootExtension
    {
        public static CustomConfigurationRoot CreateCustomConfig(this JObject appsetting,
            ConectionStringDecoderEncoderDecoder decoder)
        {
            var key = appsetting.SelectToken("ConnectionStrings.Seed").ToString(); 
            
            var dbType = appsetting.SelectToken("RequestManagerOptions.DbType").ToString();
            if (string.IsNullOrWhiteSpace(dbType))
            {
                StaticLogger.Logger.Error("DbType not found. set to default SQL.");
                dbType = "SQL";
            }

            var config = new CustomConfigurationRoot() { DbType = dbType };
            switch (dbType.ToUpper())
            {
                case "SQL":
                    var connectionString = appsetting.SelectToken("ConnectionStrings.ServiceBusContext").ToString();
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
                    var oracleConnectionString = appsetting.SelectToken("ConnectionStrings.OracleConnectionString").ToString();
                    var commandTimeout = appsetting.SelectToken("RequestManagerOptions.CommandTimeout").JsonDeserializeWithSafeTime<int>();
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
