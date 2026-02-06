
using SmsNotifStatusContradiction.Models;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data.SqlClient;
using StackExchange.Redis;
using Newtonsoft.Json;
using System.Data;
using System.Net;

namespace FetchDataFromDatabase.Program
{
    public class Program
    {

        static async Task Main(string[] args)
        {

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false);

            var config = builder.Build();
            var dbKind = config.GetSection("DBKind").Value;
            var dbConnectionString = string.Empty;
            var connectionStr = config.GetSection("ConnectionStrings");
            if (connectionStr != null)
            {
                if (!string.IsNullOrEmpty(dbKind) && dbKind.ToLower() == "oracle")
                {
                    var oracleConnectionStr = connectionStr.GetSection("OracleConnectionString");
                    if (oracleConnectionStr != null)
                        dbConnectionString = oracleConnectionStr.Value;
                }
                else if (!string.IsNullOrEmpty(dbKind) && dbKind.ToLower() == "sql")
                {
                    var sqlConnectionStr = connectionStr.GetSection("SqlConnectionString");
                    if (sqlConnectionStr != null)
                        dbConnectionString = sqlConnectionStr.Value;
                }

                var redisConfigurationSection = config.GetSection("RedisConfigurations");
                var redisConfigurations = RedisConfigurations.Create(redisConfigurationSection);


                if (string.IsNullOrWhiteSpace(dbConnectionString))
                    Console.WriteLine("connectionString of db is empty!");
                else
                {
                    var notifStatuses = GetAllDataFromDataBase(dbConnectionString, dbKind);
                    if (notifStatuses is null || !notifStatuses.Any())
                        Console.WriteLine("can not fetch any data from db!");
                    else
                        InsertToRedis(notifStatuses, redisConfigurations);
                }
            }
            else
                Console.WriteLine("connectionString is empty!");
            Console.ReadKey();
        }
        private static List<SmsNotifStatus> GetAllDataFromDataBase(string dbConnectionString, string dbKind)
        {

            var NotifStatus = new List<SmsNotifStatus>();
            try
            {
                if (!string.IsNullOrEmpty(dbKind) && dbKind.ToLower() == "oracle")
                {
                    using (var con = new OracleConnection(dbConnectionString))
                    {
                        var cmd = new OracleCommand();
                        cmd.Connection = con;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "SELECT * FROM dbo.SmsNotifStatus";
                        con.Open();
                        var dataReader = cmd.ExecuteReader();
                        if (dataReader is null)
                            Console.WriteLine("data of db is empty!");
                        else
                        {
                            while (dataReader.Read())
                            {
                                var smsNotif = SmsNotifStatus.CreateFromOracle(dataReader);
                                NotifStatus.Add(smsNotif);
                            }
                        }
                        con.Close();
                        return NotifStatus;
                    }
                }
                else
                {
                    using (var con = new SqlConnection(dbConnectionString))
                    {
                        var cmd = new SqlCommand();
                        cmd.Connection = con;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "SELECT * FROM dbo.SmsNotifStatus";
                        con.Open();
                        var dataReader = cmd.ExecuteReader();
                        if (dataReader is null)
                            Console.WriteLine("data of db is empty!");
                        else
                        {
                            while (dataReader.Read())
                            {
                                var smsNotif = SmsNotifStatus.CreateFromSql(dataReader);
                                NotifStatus.Add(smsNotif);
                            }
                        }
                        con.Close();
                        return NotifStatus;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("exception occured in fetch data from dataBase!", ex);
            }
        }
        private static void InsertToRedis(List<SmsNotifStatus> NotifStatus, RedisConfigurations generalConfig)
        {
            try
            {
                var configOptions = GetConfigurationOptions(generalConfig);

                ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(configOptions);
                var db = redis.GetDatabase();

                foreach (var item in NotifStatus)
                {
                    var response = Response.Create(item);
                    var redisKey = $"SmsNotifStatus:{item.MobileNumber}";
                    var esbCacheItem = EsbCacheItem.Create(response, DateTime.Now, HttpStatusCode.OK, "application/json");

                    var isExist = db.KeyExists(redisKey);
                    if (isExist)
                        db.KeyDelete(redisKey);
                   
                    db.SetAddAsync(redisKey, JsonConvert.SerializeObject(esbCacheItem));
                    db.KeyExpire(redisKey, TimeSpan.FromDays(2));
                    Console.WriteLine($"redisKey:{redisKey} added.");
                }

                Console.ReadKey();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private static ConfigurationOptions GetConfigurationOptions(RedisConfigurations generalConfig)
        {
            var congfig = new ConfigurationOptions()
            {
                Password = generalConfig.Password,
                SslHost = generalConfig.Hosts,
                AsyncTimeout = generalConfig.AsyncTimeout,
                ConnectTimeout = generalConfig.ConnectTimeout,
                ConnectRetry = generalConfig.ConnectRetry,
                DefaultDatabase = generalConfig.Database,
                ConfigCheckSeconds = generalConfig.ConfigCheckInterval,
                AbortOnConnectFail = false,
            };
            var endPoints = generalConfig.Hosts.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            endPoints.ForEach(x => congfig.EndPoints.Add(x));
            return congfig;
        }
    }

}