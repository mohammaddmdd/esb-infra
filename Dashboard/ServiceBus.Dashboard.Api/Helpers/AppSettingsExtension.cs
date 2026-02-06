using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using ServiceBus.ApiGateway.Core.Business;
using Newtonsoft.Json.Linq;
using SharedLibrary_Temp;

namespace ServiceBus.Dashboard.Api.Helpers
{
    internal static class AppSettingsExtension
    {
        public static CustomConfigurationRoot CreateCustomConfig(this JObject appsetting,
            ConectionStringDecoderEncoderDecoder decoder, bool decodeConnectionString)
        {
            var dbType = appsetting.SelectToken("RequestManagerOptions.DbType").ToString();
            if (string.IsNullOrWhiteSpace(dbType))
            {
                StaticLogger.Logger.Error("DbType not found. set to default SQL.");
                dbType = "SQL";
            }

            var config = new CustomConfigurationRoot() {
                DbType = dbType,
                CommandTimeout = appsetting.SelectToken("GeneralOptions.CommandTimeout").ToSafeInt(),
                HistoryOptions = appsetting.SelectToken("HistoryOptions").JsonDeserializeWithSafeTime<HistoryOptions>()
            };

            config.ConnectionString = GetConnectionString(appsetting, decoder, decodeConnectionString);
            return config;
        }

        public static string GetConnectionString(JObject appsetting,
            ConectionStringDecoderEncoderDecoder decoder, bool decodeConnectionString)
        {
            var key = appsetting.SelectToken("ConnectionStrings.Seed").ToString();
            var dbType = appsetting.SelectToken("RequestManagerOptions.DbType").ToString();
            if (string.IsNullOrWhiteSpace(dbType))
            {
                StaticLogger.Logger.Error("DbType not found. set to default SQL.");
                dbType = "SQL";
            }

            string connectionString = "";
            switch (dbType.ToUpper())
            {
                case "SQL":
                    connectionString = appsetting.SelectToken("ConnectionStrings.ServiceBusContext").ToString();
                    break;
                case "ORACLE":
                    connectionString = appsetting.SelectToken("ConnectionStrings.OracleConnectionString").ToString();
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
