using JsonFlatten;
using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
	public class InfraAppSettingHandler
	{
		//private static string EncryptionKey = string.Empty;
		//private static string _connectionString = string.Empty;
		//private static bool _isDevelopment = false;
		//private static string _environmentName = string.Empty;
		//private static string _dbType = string.Empty;
		private readonly IConfiguration configuration;

		public InfraAppSettingHandler(IConfiguration configuration)
		{
			this.configuration = configuration;
		}

		//public JObject GetInfraAppSettings(string appName, string version, string ip, bool isDevelopment)
		//{
		//	try
		//	{
		//		_isDevelopment = isDevelopment;
		//		GetEnvironmentVariable(isDevelopment);
		//		var _version = GetVersionFile(version);
		//		var backups = new List<InfraAppSettingsBackup>();

		//		StringBuilder dataCond = new StringBuilder();
		//		StringBuilder parentDateCond = new StringBuilder();

		//		if (_environmentName.ToLower() != "dotin")
		//		{
		//			dataCond.Append($" and a.Using_Version <= {_version}");
		//			parentDateCond.Append($" and Using_Version <= {_version}");
		//		}

		//		Log.Information($"GetInfraAppSettings. Environment:{_environmentName}, DbType:{_dbType}, Version:{version}, Ip:{ip}");

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{ip}' and isenabled = 1), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and isenabled = 1 and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, to_clob(default_value) as value, isencrypted, Using_Version from dbo.infraappsettings where app_name = '{appName}' {parentDateCond} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' {dataCond} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' {dataCond} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version from parentvalue a";

		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr.GetString(2) == "1")
		//							backups.Add(new InfraAppSettingsBackup { Path = dr.GetString(0), Value = DecryptRsaAsync(dr.SafeGetString(1)), Version = dr.GetString(3).ToSafeLong() });
		//						else
		//							backups.Add(new InfraAppSettingsBackup { Path = dr.GetString(0), Value = dr.SafeGetString(1), Version = dr.GetString(3).ToSafeLong() });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else if (_dbType == "SQL")
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{ip}' and isenabled = 1), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and isenabled = 1 and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, default_value as value, isencrypted, Using_Version from dbo.infraappsettings where [app_name] = '{appName}' and Using_Version <= {_version} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' and a.Using_Version <= {_version} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' and a.Using_Version <= {_version} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version from parentvalue a";

		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr[2].ToSafeString() == "True")
		//							backups.Add(new InfraAppSettingsBackup { Path = dr[0].ToSafeString(), Value = DecryptRsaAsync(dr[1].ToSafeString()), Version = dr[3].ToSafeString().ToSafeLong() });
		//						else
		//							backups.Add(new InfraAppSettingsBackup { Path = dr[0].ToSafeString(), Value = dr[1].ToSafeString(), Version = dr[3].ToSafeString().ToSafeLong() });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}

		//		var GroupByMultipleKeysMS = backups.GroupBy(x => new { x.Path })
		//					.Select(g => new
		//					{
		//						g.Key.Path,
		//						g.OrderByDescending(x => x.Version).LastOrDefault().Value,
		//					}).ToDictionary(s => s.Path, t => t.Value);

		//		return GroupByMultipleKeysMS.Unflatten();
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}

		//public Dictionary<string, object> GetInfraAppSetting(string appName, string version, string nodeKey)
		//{
		//	try
		//	{
		//		GetEnvironmentVariable(_isDevelopment);
		//		var _version = GetVersionFile(version);
		//		var dic = new Dictionary<string, object>();

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, to_clob(default_value) as value, isencrypted from dbo.infraappsettings where app_name = '{appName}' and Using_Version = {_version} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' and a.Using_Version >= {_version} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' and a.Using_Version >= {_version} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted from parentvalue a";


		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr.GetString(2) == "1")
		//							dic.Add(dr.GetString(0), DecryptRsaAsync(dr.SafeGetString(1)));
		//						else
		//							dic.Add(dr.GetString(0), dr.SafeGetString(1));
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else if (_dbType == "SQL")
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, default_value as value, isencrypted from dbo.infraappsettings where [app_name] = '{appName}' and Using_Version = {_version} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' and a.Using_Version >= {_version} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' and a.Using_Version >= {_version} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted from parentvalue a";

		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr[2].ToSafeString() == "True")
		//							dic.Add(dr[0].ToSafeString(), DecryptRsaAsync(dr[1].ToSafeString()));
		//						else
		//							dic.Add(dr[0].ToSafeString(), dr[1].ToSafeString());
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}

		//		return dic;
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}

		//public List<InfraAppSettingsBackup> GetInfraAppSettingForVersion(string appName, string nodeKey)
		//{
		//	try
		//	{
		//		GetEnvironmentVariable(_isDevelopment);
		//		var backups = new List<InfraAppSettingsBackup>();

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, to_clob(default_value) as value, isencrypted, Using_Version from dbo.infraappsettings where app_name = '{appName}' and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}'" +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}'" +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version from parentvalue a";

		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr.GetString(2) == "1")
		//							backups.Add(new InfraAppSettingsBackup { Path = dr.GetString(0), Value = DecryptRsaAsync(dr.SafeGetString(1)), Version = dr.GetString(3).ToSafeLong() });
		//						else
		//							backups.Add(new InfraAppSettingsBackup { Path = dr.GetString(0), Value = dr.SafeGetString(1), Version = dr.GetString(3).ToSafeLong() });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else if (_dbType == "SQL")
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, default_value as value, isencrypted, Using_Version from dbo.infraappsettings where [app_name] = '{appName}' and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}'" +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}'" +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version from parentvalue a";

		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr[2].ToSafeString() == "True")
		//							backups.Add(new InfraAppSettingsBackup { Path = dr[0].ToSafeString(), Value = DecryptRsaAsync(dr[1].ToSafeString()), Version = dr[3].ToSafeString().ToSafeLong() });
		//						else
		//							backups.Add(new InfraAppSettingsBackup { Path = dr[0].ToSafeString(), Value = dr[1].ToSafeString(), Version = dr[3].ToSafeString().ToSafeLong() });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}

		//		return backups;
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}

		//public List<InfraAppSettingsBackup> GetInfraDownloadAppSettings(string appName, string version, string nodeKey)
		//{
		//	try
		//	{
		//		GetEnvironmentVariable(_isDevelopment);
		//		var _version = GetVersionFile(version);
		//		var backups = new List<InfraAppSettingsBackup>();

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, to_clob(default_value) as value, isencrypted, Using_Version from dbo.infraappsettings where app_name = '{appName}' and Using_Version <= {_version} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' and a.Using_Version <= {_version} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' and a.Using_Version <= {_version} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version from parentvalue a";

		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr.GetString(2) == "1")
		//							backups.Add(new InfraAppSettingsBackup { Path = dr.GetString(0), Value = DecryptRsaAsync(dr.SafeGetString(1)), Version = dr.GetString(3).ToSafeLong() });
		//						else
		//							backups.Add(new InfraAppSettingsBackup { Path = dr.GetString(0), Value = dr.SafeGetString(1), Version = dr.GetString(3).ToSafeLong() });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else if (_dbType == "SQL")
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, default_value as value, isencrypted, Using_Version from dbo.infraappsettings where [app_name] = '{appName}' and Using_Version <= {_version} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' and a.Using_Version <= {_version} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' and a.Using_Version <= {_version} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version from parentvalue a";

		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr[2].ToSafeString() == "True")
		//							backups.Add(new InfraAppSettingsBackup { Path = dr[0].ToSafeString(), Value = DecryptRsaAsync(dr[1].ToSafeString()), Version = dr[3].ToSafeString().ToSafeLong() });
		//						else
		//							backups.Add(new InfraAppSettingsBackup { Path = dr[0].ToSafeString(), Value = dr[1].ToSafeString(), Version = dr[3].ToSafeString().ToSafeLong() });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}

		//		return backups;
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}

		//public List<InfraAppSettingsVersion> GetInfraDownloadAppSettings(string appName, long fromVersion, long toVersion, string nodeKey, string search = "")
		//{
		//	try
		//	{
		//		GetEnvironmentVariable(_isDevelopment);
		//		StringBuilder dataCond = new StringBuilder();
		//		StringBuilder parentDateCond = new StringBuilder();
		//		StringBuilder searchCond = new StringBuilder();
		//		StringBuilder parentSearchCond = new StringBuilder();

		//		if (fromVersion != 0 && toVersion != 0)
		//		{
		//			dataCond.Append($" and a.Using_Version >= {fromVersion} and a.Using_Version <= {toVersion} ");
		//			parentDateCond.Append($" and Using_Version >= {fromVersion} and Using_Version <= {toVersion} ");
		//		}
		//		else if (fromVersion != 0)
		//		{
		//			dataCond.Append($" and a.Using_Version >= {fromVersion} ");
		//			parentDateCond.Append($" and Using_Version >= {fromVersion} ");
		//		}
		//		else if (toVersion != 0)
		//		{
		//			dataCond.Append($" and a.Using_Version <= {toVersion} ");
		//			parentDateCond.Append($" and Using_Version <= {toVersion} ");
		//		}

		//		if (!string.IsNullOrWhiteSpace(search))
		//		{
		//			searchCond.Append($" and lower(a.path) like '%{search}%' ");
		//			parentSearchCond.Append($" and lower(path) like '%{search}%' ");
		//		}

		//		var backups = new List<InfraAppSettingsVersion>();

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, to_clob(default_value) as value, isencrypted, Using_Version, Id from dbo.infraappsettings where app_name = '{appName}' {parentDateCond} {parentSearchCond} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version, a.Id from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' {dataCond} {searchCond} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version, a.Id from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' {dataCond} {searchCond} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version, Id from parentvalue a";

		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr.GetString(2) == "1")
		//							backups.Add(new InfraAppSettingsVersion { Path = dr.GetString(0), Value = DecryptRsaAsync(dr.SafeGetString(1)), Version = dr.GetString(3).ToSafeLong(), Id = Guid.Parse(dr.GetString(4)) });
		//						else
		//							backups.Add(new InfraAppSettingsVersion { Path = dr.GetString(0), Value = dr.SafeGetString(1), Version = dr.GetString(3).ToSafeLong(), Id = Guid.Parse(dr.GetString(4)) });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else if (_dbType == "SQL")
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $" with childnodekey as ( select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where node_key is not null and bank_name = '{_environmentName}' and node_key = '{nodeKey}'), " +
		//							$" childvalue as (select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where bank_name = '{_environmentName}' and node_key is null and value is not null and INFRAAPPSETTINGID not in (select INFRAAPPSETTINGID from childnodekey)), " +
		//							$" parentvalue as (select path, default_value as value, isencrypted, Using_Version, Id from dbo.infraappsettings where [app_name] = '{appName}' {parentDateCond} {parentSearchCond} and id not in (select INFRAAPPSETTINGID from childvalue) and id not in (select INFRAAPPSETTINGID from childnodekey)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version, a.Id from dbo.infraappsettings a join childnodekey b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' {dataCond} {searchCond} " +
		//							$" union all " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version, a.Id from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.[app_name] = '{appName}' {dataCond} {searchCond} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version, Id from parentvalue a";

		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr[2].ToSafeString() == "True")
		//							backups.Add(new InfraAppSettingsVersion { Path = dr[0].ToSafeString(), Value = DecryptRsaAsync(dr[1].ToSafeString()), Version = dr[3].ToSafeString().ToSafeLong(), Id = Guid.Parse(dr[4].ToSafeString()) });
		//						else
		//							backups.Add(new InfraAppSettingsVersion { Path = dr[0].ToSafeString(), Value = dr[1].ToSafeString(), Version = dr[3].ToSafeString().ToSafeLong(), Id = Guid.Parse(dr[4].ToSafeString()) });
		//					}

		//				dr.Close();
		//				connection.Close();
		//			}
		//		}

		//		return backups;
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}


		//public List<InfraAppSettingsResponseModel> GetAppSettingsCompare(string appName, long bankVersion, long toVersion, string environmentName)
		//{
		//	try
		//	{
		//		GetEnvironmentVariable(_isDevelopment);
		//		StringBuilder dataCond = new StringBuilder();
		//		StringBuilder parentDateCond = new StringBuilder();

		//		dataCond.Append($" and a.Using_Version > {bankVersion} and a.Using_Version <= {toVersion} ");
		//		parentDateCond.Append($" and Using_Version > {bankVersion} and Using_Version <= {toVersion} ");

		//		var backups = new List<InfraAppSettingsResponseModel>();

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $" with childvalue as (select INFRAAPPSETTINGID, to_clob(value) as value from dbo.infraappsettingvalues where bank_name = '{environmentName}' and node_key is null and value is not null), " +
		//							$" parentvalue as (select path, to_clob(default_value) as value, isencrypted, Using_Version, Id from dbo.infraappsettings where app_name = '{appName}' {parentDateCond} " +
		//							$" and id not in (select INFRAAPPSETTINGID from childvalue)) " +
		//							$" select a.path, b.value, a.isencrypted, a.Using_Version, a.Id from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//							$" where a.app_name = '{appName}' {dataCond} " +
		//							$" union all " +
		//							$" select a.path, a.value, a.isencrypted, a.Using_Version, Id from parentvalue a";

		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr.GetString(2) == "1")
		//							backups.Add(new InfraAppSettingsResponseModel { Path = dr.GetString(0), Value = DecryptRsaAsync(dr.SafeGetString(1)), Id = Guid.Parse(dr.GetString(4)) });
		//						else
		//							backups.Add(new InfraAppSettingsResponseModel { Path = dr.GetString(0), Value = dr.SafeGetString(1), Id = Guid.Parse(dr.GetString(4)) });
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else if (_dbType == "SQL")
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $" with childvalue as (select INFRAAPPSETTINGID, [value] as value from dbo.infraappsettingvalues where bank_name = '{environmentName}' and node_key is null and value is not null), " +
		//						   $" parentvalue as (select path, to_clob(default_value) as value, isencrypted, Using_Version, Id from dbo.infraappsettings where [app_name] = '{appName}' {parentDateCond} " +
		//						   $" and id not in (select INFRAAPPSETTINGID from childvalue)) " +
		//						   $" select a.path, b.value, a.isencrypted, a.Using_Version, a.Id from dbo.infraappsettings a join childvalue b on a.id = b.INFRAAPPSETTINGID " +
		//						   $" where a.[app_name] = '{appName}' {dataCond} " +
		//						   $" union all " +
		//						   $" select a.path, a.value, a.isencrypted, a.Using_Version, Id from parentvalue a";

		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						if (dr[2].ToSafeString() == "True")
		//							backups.Add(new InfraAppSettingsResponseModel { Path = dr[0].ToSafeString(), Value = DecryptRsaAsync(dr[1].ToSafeString()), Id = Guid.Parse(dr[4].ToSafeString()) });
		//						else
		//							backups.Add(new InfraAppSettingsResponseModel { Path = dr[0].ToSafeString(), Value = dr[1].ToSafeString(), Id = Guid.Parse(dr[4].ToSafeString()) });
		//					}

		//				dr.Close();
		//				connection.Close();
		//			}
		//		}

		//		return backups;
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}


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

				if (dbType == "ORACLE")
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
				else if (dbType == "SQL")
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
				Log.Fatal(ex, ex.Message);
				Console.WriteLine(ex);
				throw;
			}
		}

		private void GetEnvironmentVariable(bool isDevelopment)
		{
			//_environmentName = configuration.GetSection("GeneralOptions:BankName").ToString();
			//_dbType = configuration.GetSection("ConnectionStrings:DbType").ToString();
			//if (_dbType.ToLower() == "sql")
			//	_connectionString = configuration.GetSection("ConnectionStrings:ServiceBusContext").ToString();
			//else
			//	_connectionString = configuration.GetSection("ConnectionStrings:OracleConnectionString").ToString();

			//if (!isDevelopment)
			//{
			//	_environmentName = Environment.GetEnvironmentVariable("ESB_EnvironmentName", EnvironmentVariableTarget.Machine)?.ToLower();
			//	_connectionString = Environment.GetEnvironmentVariable("ESB_ConnectionString", EnvironmentVariableTarget.Machine);
			//}

			//if (string.IsNullOrEmpty(_environmentName))
			//{
			//	if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ESB_EnvironmentName")))
			//		_environmentName = Environment.GetEnvironmentVariable("ESB_EnvironmentName")?.ToLower();
			//	else
			//		_environmentName = "dotin";
			//}

			//if (string.IsNullOrEmpty(_connectionString))
			//	_connectionString = Environment.GetEnvironmentVariable("ESB_ConnectionString");

			//if (_connectionString == null || _connectionString.Contains("SERVICE_NAME"))
			//	_dbType = "ORACLE";
			//else
			//	_dbType = "SQL";
		}

		public long GetVersionFile(string version)
		{
			var v = version.Split('.');
			StringBuilder num = new StringBuilder();
			for (int i = 0; i < v.Length; i++)
			{
				if (i == 0)
					num.Append(v[i]);
				else if (int.Parse(v[i]) == 0)
					num.Append("000");
				else if (int.Parse(v[i]) > 0 && int.Parse(v[i]) < 10)
					num = v[i].StartsWith("00") ? num.Append(v[i]) : num.Append("00" + v[i]);
				else if (int.Parse(v[i]) > 9 && int.Parse(v[i]) < 100)
					num = v[i].StartsWith('0') ? num.Append(v[i]) : num.Append("0" + v[i]);
				else
					num.Append(v[i]);
			}

			if (v.Length == 3)
				num.Append("000");

			return long.Parse(num.ToString());
		}

		//public string DecryptRsaAsync(string txt)
		//{
		//	string result = string.Empty;
		//	if (string.IsNullOrEmpty(txt))
		//		return result;

		//	if (string.IsNullOrEmpty(EncryptionKey))
		//		GetEncryptionKeyFromDb();

		//	txt = txt.Replace(Constants.IsEncrypted, string.Empty);
		//	var csp = new RSACryptoServiceProvider();
		//	csp.FromXmlString(EncryptionKey);
		//	var bytesCypherText = Convert.FromBase64String(txt);
		//	var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);
		//	result = Encoding.UTF8.GetString(bytesPlainTextData);

		//	return result;
		//}

		//private void GetEncryptionKeyFromDb()
		//{
		//	try
		//	{
		//		GetEnvironmentVariable(_isDevelopment);

		//		if (_dbType == "ORACLE")
		//		{
		//			using (OracleConnection connection = new OracleConnection(_connectionString))
		//			{
		//				var query = $"SELECT ENCRYPTIONKEY FROM dbo.SystemSettings";
		//				OracleCommand command = new OracleCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				OracleDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						EncryptionKey = dr.GetString(0);
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//		else
		//		{
		//			using (SqlConnection connection = new SqlConnection(_connectionString))
		//			{
		//				var query = $"SELECT ENCRYPTIONKEY FROM dbo.SystemSettings";
		//				SqlCommand command = new SqlCommand(query);
		//				command.Connection = connection;

		//				connection.Open();
		//				command.ExecuteNonQuery();
		//				SqlDataReader dr = command.ExecuteReader();
		//				if (dr.HasRows)
		//					while (dr.Read())
		//					{
		//						EncryptionKey = dr[0].ToSafeString();
		//					}
		//				dr.Close();
		//				connection.Close();
		//			}
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Fatal(ex, ex.Message);
		//		Console.WriteLine(ex);
		//		throw;
		//	}
		//}

	}
}
