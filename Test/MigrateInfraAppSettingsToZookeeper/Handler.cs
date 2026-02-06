using Microsoft.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.Zookeeper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigrateInfraAppSettingsToZookeeper;

public class InfraAppSettingForZookeeper
{
	public string App_Name { get; set; }
	public string Path { get; set; }
	public string Default_Value { get; set; }
	public string Bank_Name { get; set; }
	public string Node_Key { get; set; }
	public string Value { get; set; }
}

public class Handler
{
	public List<InfraAppSettingForZookeeper> ExportSettingsToZookeeper(string dbType, string connectionString)
	{
		try
		{
			var settings = new List<InfraAppSettingForZookeeper>();
			var query = $@"SELECT a.APP_NAME,a.PATH,a.DEFAULT_VALUE,NULL BANK_NAME,NULL NODE_KEY,NULL VALUE
FROM dbo.INFRAAPPSETTINGS a
UNION ALL
SELECT a.APP_NAME,a.PATH,a.DEFAULT_VALUE,n.BANK_NAME,n.NODE_KEY,n.VALUE
FROM dbo.INFRAAPPSETTINGVALUES n 
INNER JOIN dbo.INFRAAPPSETTINGS a on a.ID=n.INFRAAPPSETTINGID
where n.ISENABLED=1
";

			if (dbType.ToUpper() == "ORACLE")
			{
				using (OracleConnection connection = new OracleConnection(connectionString))
				{
					OracleCommand command = new OracleCommand(query);
					command.Connection = connection;

					connection.Open();
					command.ExecuteNonQuery();
					OracleDataReader dr = command.ExecuteReader();
					if (dr.HasRows)
						while (dr.Read())
						{
							settings.Add(new InfraAppSettingForZookeeper
							{
								App_Name = dr.GetString(0),
								Path = dr.GetString(1),
								Default_Value = dr.SafeGetString(2),
								Bank_Name = dr.SafeGetString(3),
								Node_Key = dr.SafeGetString(4),
								Value = dr.SafeGetString(5)
							});
						}
					dr.Close();
					connection.Close();
				}
			}
			else if (dbType.ToUpper() == "SQL")
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					SqlCommand command = new SqlCommand(query);
					command.Connection = connection;

					connection.Open();
					command.ExecuteNonQuery();
					SqlDataReader dr = command.ExecuteReader();
					if (dr.HasRows)
						while (dr.Read())
						{
							settings.Add(new InfraAppSettingForZookeeper
							{
								App_Name = dr.GetString(0),
								Path = dr.GetString(1),
								Default_Value = dr.SafeGetString(2),
								Bank_Name = dr.SafeGetString(3),
								Node_Key = dr.SafeGetString(4),
								Value = dr.SafeGetString(5)
							});
						}

					dr.Close();
					connection.Close();
				}
			}

			return settings;
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex);
			throw;
		}
	}

	public async Task ExportInfraSettingsToZookeeper(string zookeeperUrl, string dbType, string connectionString, bool isOverride = false)
	{
		var dbAppsettings = ExportSettingsToZookeeper(dbType, connectionString);

		Console.WriteLine("Start DB AppSettings:");
		foreach (var item in dbAppsettings)
			Console.WriteLine($"App: {item.App_Name} \t Path:{item.Path} \t Node: {(!string.IsNullOrWhiteSpace(item.Node_Key) && !string.IsNullOrWhiteSpace(item.Bank_Name) ? "default" : item.Node_Key)} \t Value:{(!string.IsNullOrWhiteSpace(item.Node_Key) && !string.IsNullOrWhiteSpace(item.Bank_Name)?item.Value:item.Default_Value)} \t ");
		Console.WriteLine("END DB AppSettings:");

		var settings = dbAppsettings.GroupBy(m => new { m.App_Name, m.Path });


		var zookeeper = new ZooKeeperClient(zookeeperUrl, 9999999);

		foreach (var item in settings)
		{
			var orig = item.FirstOrDefault();
			await zookeeper.SavePathValue(orig.Path, orig.Default_Value, (NodeType)Enum.Parse(typeof(NodeType), orig.App_Name, ignoreCase: true), null, isOverride);

			var perNodes = item.Where(m => !string.IsNullOrWhiteSpace(m.Node_Key) && !string.IsNullOrWhiteSpace(m.Bank_Name));
			foreach (var itemNode in perNodes)
				await zookeeper.SavePathValue(itemNode.Path, itemNode.Value, (NodeType)Enum.Parse(typeof(NodeType), itemNode.App_Name, ignoreCase: true), itemNode.Node_Key, isOverride);
		}

		Console.WriteLine("Done added to zookeeper");
	}
}


public static class Extentions
{
	public static string SafeGetString(this SqlDataReader reader, int colIndex)
	{
		if (!reader.IsDBNull(colIndex))
			return reader.GetString(colIndex);
		return string.Empty;
	}

	public static string SafeGetString(this OracleDataReader reader, int colIndex)
	{
		if (!reader.IsDBNull(colIndex))
			return reader.GetString(colIndex);
		return string.Empty;
	}
}