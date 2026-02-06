using UpdateAppSettings;
using Microsoft.Extensions.Configuration;

class UpdateAppSetting
{
    static void Main()
    {
        var configuration = new ConfigurationBuilder()
                 .AddJsonFile("appsettings.json", false, false)
                 .Build();
        var connectionString = GetConnectionString(configuration);
        var dbContext = new EsbDbContext(connectionString);

        var mediatorOptions = GetMediatorOptions(configuration);
        var appSettings = (from appSet in dbContext.AppSettings
                           where string.IsNullOrWhiteSpace(appSet.Value) || appSet.Value == "x" || appSet.Value == "X" || appSet.Value == "NULL"
                           select appSet).ToList();

        foreach (var appSetting in appSettings)
        {
            var mediatorOptionValue = mediatorOptions.GetSection(appSetting.Key).Value;
            if (!string.IsNullOrEmpty(mediatorOptionValue))
            {
                Console.WriteLine($"ChangedKey: {appSetting.Key}, oldValue: {appSetting.Value}, newValue: {mediatorOptionValue}.");
                appSetting.Value = mediatorOptionValue;
            }
        }
        Console.WriteLine("IsOk??(y/n)");
        var readKey = Console.ReadKey();
        if (readKey.Key == ConsoleKey.Y)
        {
            Console.WriteLine("ready to save!");
            dbContext.SaveChanges(true);
            Console.WriteLine("save");
        }

        Console.ReadKey();

    }
    private static IConfigurationSection GetMediatorOptions(IConfigurationRoot configurationSection)
    {
        var requestManagerOptions = configurationSection.GetSection("RequestManagerOptions");
        var mediatorOptions = requestManagerOptions.GetSection("MediatorOptions");
        return mediatorOptions;
    }
    private static string GetConnectionString(IConfigurationRoot configurationSection)
    {
        var connectionStrings = configurationSection.GetSection("ConnectionStrings");
        var serviceBusContext = connectionStrings.GetSection("ServiceBusContext");
        return serviceBusContext.Value;
    }
}