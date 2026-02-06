
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CheckApiAppSettings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var namespacesFile = File.ReadAllLines(@"D:\InsertConfig.txt");
                var configuration = new ConfigurationBuilder()
                     .AddJsonFile("appsettings.json", false, false)
                     .Build();
                var connectionString = GetConnectionString(configuration);
                var dbContext = new EsbDbContext(connectionString);

                StreamWriter streamWriter = CreateLogfile();
                for (int i = 0; i < namespacesFile.Length; i += 3)
                {
                    string nameSpaceOption = namespacesFile[i].Substring(11);

                    var moduleApiSteps = dbContext.ModuleApiSteps.Where(x => x.NameSpace == nameSpaceOption).ToList();

                    foreach (var item in moduleApiSteps)
                    {
                        var moduleApiId = item.ModuleApiId;
                        var moduleApiAppSettings = dbContext.ModuleApiAppSettings.Where(x => x.ModuleApiId == moduleApiId).ToList();

                        string[] keys = namespacesFile[i + 1].Substring(6).Split(',');
                        var keyList = new List<Guid>();
                        keys = keys.Select(x => x.Trim()).ToArray();
                        var logSetting = string.Empty;
                        foreach (string key in keys)
                        {
                            if (string.IsNullOrWhiteSpace(key))
                                continue;

                            var keyset = dbContext.AppSettings.Where(x => x.Key == key).FirstOrDefault();
                            if (keyset != null)
                            {
                                var exKey = moduleApiAppSettings.Any(x => x.AppSettingId == keyset.Id);
                                if (exKey)
                                {
                                    logSetting = $"moduleApiId :{moduleApiId} | nameSpace :{nameSpaceOption} | Key :{keyset.Key} \n-----------------------------";
                                    Console.WriteLine(logSetting);
                                    streamWriter.WriteLine("{0}", logSetting);
                                }
                                else
                                {
                                    logSetting = $"NOT EXIST --> moduleApiId :{moduleApiId} | nameSpace :{nameSpaceOption} ; Key :{keyset.Key} \n-----------------------------";

                                    Console.WriteLine(logSetting);
                                    streamWriter.WriteLine("{0}", logSetting);
                                }

                            }
                            
                            streamWriter.Flush();
                        }
                    }
                }

                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        private static string GetConnectionString(IConfigurationRoot configurationSection)
        {
            var connectionStrings = configurationSection.GetSection("ConnectionStrings");
            var serviceBusContext = connectionStrings.GetSection("ServiceBusContext");
            return serviceBusContext.Value;
        }

        private static StreamWriter CreateLogfile()
        {
            string path = $@"D:\CheckAppSettings\{DateTime.Now:yyyyMMdd-hhmmss}-Log.txt";
            StreamWriter streamWriter;
            if (!File.Exists(path))
                streamWriter = File.CreateText(path);
            else
                streamWriter = File.AppendText(path);

            return streamWriter;
        }
    }
}
