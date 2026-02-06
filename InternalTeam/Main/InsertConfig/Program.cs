using InsertConfig;
using InsertConfig.Models;
using Microsoft.Extensions.Configuration;

class InsertConfigMain
{
    static void Main()
    {
        try
        {
            IConfigurationSection medOptions = ReadJsonFile();

            StreamWriter streamWriter = CreateLogfile();

            string[] lines = System.IO.File.ReadAllLines(@"D:\InsertConfig.txt");

            EsbDbContext dbContext = new EsbDbContext();

            for (int i = 0; i < lines.Length; i += 3)
            {
                string nameSpaces = lines[i].Substring(11);
                string[] keys = lines[i + 1].Substring(6).Split(',');
                keys = keys.Select(x => x.Trim()).ToArray();

                ModuleApiAppSettingList moduleApiAppSettingList = new ModuleApiAppSettingList();
                moduleApiAppSettingList.ModuleApiId = FindModuleApiIds(streamWriter, dbContext, nameSpaces);
                moduleApiAppSettingList.AppSettingId = FindAppSettingIds(medOptions, streamWriter, dbContext, keys);

                InsertIntoModuleApiAppSettings(streamWriter, moduleApiAppSettingList);

                streamWriter.WriteLine("----------------------------------------");
                streamWriter.Flush();
            }
            streamWriter.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #region Private Methodes
    private static IConfigurationSection ReadJsonFile()
    {
        var settings = new ConfigurationBuilder()
                 .AddJsonFile("appsettings.json", false, false)
                 .Build();
        var rqmOptions = settings.GetSection("RequestManagerOptions");
        var medOptions = rqmOptions.GetSection("MediatorOptions");
        return medOptions;
    }

    private static StreamWriter CreateLogfile()
    {
        string path = @"D:\LogfilePath.txt";
        StreamWriter streamWriter;
        if (!File.Exists(path))
            streamWriter = File.CreateText(path);
        else
            streamWriter = File.AppendText(path);

        return streamWriter;
    }

    private static void InsertIntoModuleApiAppSettings(StreamWriter streamWriter, ModuleApiAppSettingList moduleApiAppSettingList)
    {
        foreach (var _moduleApiId in moduleApiAppSettingList.ModuleApiId)
        {
            EsbDbContext dbContext = new EsbDbContext();
            foreach (var _appSettingId in moduleApiAppSettingList.AppSettingId)
            {
                var moduleApiAppSetting = new ModuleApiAppSetting()
                {
                    AppSettingId = _appSettingId,
                    ModuleApiId = _moduleApiId,
                };

                var availableModuleApiAppSetting = dbContext.ModuleApiAppSettings.Where(x => x.AppSettingId == moduleApiAppSetting.AppSettingId && x.ModuleApiId == moduleApiAppSetting.ModuleApiId);
                if (!availableModuleApiAppSetting.Any())
                {
                    dbContext.ModuleApiAppSettings.Add(moduleApiAppSetting);
                    var saveChangesDone = dbContext.SaveChanges(true) > 0;
                    if (saveChangesDone)
                        LogWrite("This ModuleApiAppSetting with AppSettingId:" + _appSettingId + " and ModuleApiId:" + _moduleApiId + " adds", streamWriter);
                    else
                        LogWrite("This ModuleApiAppSetting with AppSettingId:" + _appSettingId + " and ModuleApiId:" + _moduleApiId + " do not add", streamWriter);
                }
                else
                    LogWrite("This ModuleApiAppSetting with AppSettingId:" + _appSettingId + " and ModuleApiId:" + _moduleApiId + " Was Available", streamWriter);
            }
        }
    }

    private static List<Guid> FindAppSettingIds(IConfigurationSection medOptions, StreamWriter streamWriter, EsbDbContext dbContext, string[] keys)
    {
        var appSettingIds = new List<Guid>();
        foreach (var key in keys)
        {
            var appSettingsKey = dbContext.AppSettings.Where(x => x.Key == key);
            if (appSettingsKey.Any())
            {
                var appSettingId = appSettingsKey.Select(a => a.Id);
                LogWrite("This AppSettingId was available in AppSettingTable: Key:" + appSettingsKey.FirstOrDefault().Key + ", Value:" + appSettingsKey.FirstOrDefault().Value, streamWriter);
                appSettingIds.Add(appSettingId.FirstOrDefault());
            }
            else
            {
                var appSetting = new AppSetting()
                {
                    Key = key,
                    Value = medOptions.GetSection(key).Value,
                };
                dbContext.AppSettings.AddRange(appSetting);
                var saveChangesResult = dbContext.SaveChanges(true) > 0;

                if (saveChangesResult)
                    LogWrite("This AppSettingId was not available and addes to AppSettingTable: Key:" + appSetting.Key + ", Value:" + appSetting.Value, streamWriter);
                else
                    LogWrite("This AppSettingId was available and do not add to AppSettingTable: " + appSetting.Key, streamWriter);

                var appSettingId = dbContext.AppSettings.Where(x => x.Key == key).Select(a => a.Id);
                appSettingIds.Add(appSettingId.FirstOrDefault());
            }
        }
        return appSettingIds;
    }

    private static List<int> FindModuleApiIds(StreamWriter streamWriter, EsbDbContext dbContext, string nameSpace)
    {
        var moduleApiIds =
                        (from mediator in dbContext.Mediators
                         join moduleApiStep in dbContext.ModuleApiSteps on mediator.Id equals moduleApiStep.MediatorId
                         where mediator.NameSpace == nameSpace
                         select moduleApiStep.ModuleApiId).ToList();

        LogWrite("ModuleApiId: " + String.Join(",", moduleApiIds), streamWriter);
        return moduleApiIds;
    }

    private static void LogWrite(string logMessage, StreamWriter streamWriter)
    {
        streamWriter.WriteLine("{0}", logMessage);
    }
    #endregion
}