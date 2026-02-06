using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Reflection;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class QueueExecutorZone
    {
        //public int Id { get; set; }
        public string QueueName { get; set; }
        //public bool IsProxyZone { get; set; }

        public override string ToString() => QueueName;
        //public static implicit operator QueueExecutorZone(ActiveMqQueueName activeMqQueueName) => QueueExecutorZoneManager.Get(activeMqQueueName);
    }

    public static class QueueExecutorZoneManager
    {
        private static readonly List<QueueExecutorZone> queueExecutors = new List<QueueExecutorZone>();

        public static void Initial(string connectionString = "", string dbType = "")
        {
            if (!string.IsNullOrEmpty(connectionString))
            {
                if (dbType == "SQL")
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = con.CreateCommand();
                        cmd.CommandText = "SELECT [Id],[QueueName],[IsProxyZone] FROM [dbo].[ExecutorZones]";
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                            while (dr.Read())
                            {
                                queueExecutors.Add(new QueueExecutorZone { QueueName = dr.GetString(1) });
                            }
                        dr.Close();
                        con.Close();
                    }
                }
                else if (dbType == "ORACLE")
                {
                    using (OracleConnection connection = new OracleConnection(connectionString))
                    {
                        OracleCommand command = new OracleCommand("SELECT Id,QueueName,IsProxyZone FROM dbo.ExecutorZones");
                        command.Connection = connection;
                        try
                        {
                            connection.Open();
                            command.ExecuteNonQuery();
                            OracleDataReader dr = command.ExecuteReader();
                            if (dr.HasRows)
                                while (dr.Read())
                                {
                                    queueExecutors.Add(new QueueExecutorZone { QueueName = dr.GetString(1) });
                                }
                            dr.Close();
                            connection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                }
            }
            else
            {
                queueExecutors.Add(new QueueExecutorZone { QueueName = "Dmz" });
                queueExecutors.Add(new QueueExecutorZone { QueueName = "Mz" });
            }

            queueExecutors.Add(new QueueExecutorZone { QueueName = "Transactions" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "TransactionsSync" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "ProxyException" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "BtmException" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "BtmExceptionPool" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "EsbAsyncRequest" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "Reversetransactions" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "EndpointLogs" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "Notifications" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "Ard" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "ReverseJobs" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "ReverseTransactionResponses" });
            queueExecutors.Add(new QueueExecutorZone { QueueName = "ReverseInProgress" });
        }

        public static void AddQueueExecuter(string queueName)
        {
            if (queueExecutors.Count == 0)  Initial();

            if (queueExecutors.Any(executer => executer.QueueName == queueName))
                throw new Exception($"Duplicate queueExecutors : {queueName}");
                
            queueExecutors.Add(new QueueExecutorZone { QueueName = queueName });
        }

        public static List<QueueExecutorZone> GetList()
        {
            if (queueExecutors.Count == 0) Initial();
            return queueExecutors;
        }

        private static QueueExecutorZone Get(string queueName)
        {
            return GetList().Single(m => m.QueueName.ToLower() == queueName.ToLower());
        }


        public static QueueExecutorZone TryGet(string queueName)
        {
            return GetList().SingleOrDefault(m => m.QueueName.ToLower() == queueName.ToLower());
        }

        public static QueueExecutorZone Get(ActiveMqQueueName activeMqQueueName)
        {
            return Get(activeMqQueueName.ToString());
        }

        public static QueueExecutorZone GetOrAdd(string queueName)
        {
            var zones = GetList().Where(m => m.QueueName.ToLower() == queueName.ToLower()).ToList();
            if (zones.Count == 0)
                AddQueueExecuter(queueName);

            return Get(queueName);
        }


        public static QueueExecutorZone Deserialize(string inputModel)
        {
            if (string.IsNullOrWhiteSpace(inputModel) || inputModel.Length == 1)
                inputModel = inputModel == "1" ? "Mz" : "Dmz";
            else
            {
                inputModel = inputModel.ToLower();
                inputModel = inputModel.Substring(0, 1).ToUpper() + inputModel.Substring(1);
            }

            return new QueueExecutorZone { QueueName = inputModel };
        }

        public static QueueExecutorZone Deserialize(ActiveMqQueueName? oldZoneField, string executorZoneField)
        {
            return Deserialize(string.IsNullOrWhiteSpace(executorZoneField) ? oldZoneField.ToString() : executorZoneField);
        }

        public static string Serialize(this QueueExecutorZone model)
        {
            return model?.QueueName ?? "";
        }

        public static string AppendAppVersion(this string queueName)
        {
            return $"{queueName}{AppVersion()}";
        }

        public static string AppVersion()
        {
            return $"_{Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString()}v";
        }
    }
}


