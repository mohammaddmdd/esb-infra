// See https://aka.ms/new-console-template for more information
using Castle.Core.Configuration;
using Microsoft.Extensions.Configuration;
using MigrateInfraAppSettingsToZookeeper;
using org.apache.zookeeper;
using DotNet.Extensions.Configuration.Zookeeper;

Console.WriteLine("Hello, World! Migrate Infra appSettings from db to zookeeper");


Console.WriteLine("enter operation type: enter 1 for migrate to db, enter 2 for read configs from zookeeper");
string op = Console.ReadLine();

switch (op)
{
	case "1":
		DoMigrateToDb();
		break;
	case "2":
		ReadConfigFromZookeeper();
		break;
	default:
		Console.WriteLine("operation type not valid!");
		break;
}

Console.ReadKey();

static void DoMigrateToDb()
{
	string zookeeperAddress = string.Empty;
	string dbType = string.Empty;
	string connectionString = string.Empty;
	string isoverride = string.Empty;

	Console.WriteLine("Enter Zookeeper address: (like: 10.100.7.23:2181)");
	zookeeperAddress = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");

	Console.WriteLine("Enter db type: (oracle or sql)");
	dbType = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");

	Console.WriteLine("Enter connection string: (you can read connection string from environmet variable)");
	connectionString = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");

	Console.WriteLine("override in zookeeper?: (yes: 1, no: any)");
	isoverride = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");

	Console.WriteLine("starting ...");

	Handler handler = new Handler();
	handler.ExportInfraSettingsToZookeeper(zookeeperAddress, dbType, connectionString, isoverride == "1");
}

static void ReadConfigFromZookeeper()
{
	string zookeeperAddress = string.Empty;
	string zookeeperCredentional = string.Empty;
	string zookeeperSchema = string.Empty;
	string zookeeperPath = string.Empty;

	Console.WriteLine("Enter Zookeeper address: (like: 10.100.8.184:2383)");
	zookeeperAddress = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");

	Console.WriteLine("Enter Zookeeper credentional: (like: user:pass -> sasluser:245970 or empty for ignore)");
	zookeeperCredentional = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");

	if (!string.IsNullOrWhiteSpace(zookeeperCredentional))
	{
		Console.WriteLine("Enter Zookeeper schema: (like: digest or sasl)");
		zookeeperSchema = Console.ReadLine();
		Console.WriteLine("-----------------------------------------------------------------------------");
	}

	Console.WriteLine("Enter Zookeeper path: (like: / or /config)");
	zookeeperPath = Console.ReadLine();
	Console.WriteLine("-----------------------------------------------------------------------------");


	//zookeeperAddress = "10.100.8.184:2383";
	//zookeeperCredentional = "";
	//zookeeperCredentional = "sasluser:245970";
	//zookeeperSchema = "digest";
	//zookeeperPath = "/ach/default";

	var configuration = new ConfigurationBuilder()
		.AddZookeeper(option =>
		{
			option.ConnectionString = zookeeperAddress;
			option.ConnectionTimeout = 60000;
			option.RootPath = zookeeperPath;
			option.SessionTimeout = 60000;
			if (!string.IsNullOrWhiteSpace(zookeeperCredentional))
				option.AddAuthInfo(zookeeperSchema, System.Text.Encoding.UTF8.GetBytes(zookeeperCredentional));
		})
	.Build();

	var childs = configuration.GetChildren();
	Console.WriteLine($"childs count: {childs.Count()}");

}