using Dapper;
using Microsoft.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.DbHandlers;

public class DbHandler
{
	private DbType dbType;
	private string connectionString;

	public enum DbType
	{
		Sql,
		Oracle
	}

	public DbHandler(DbType dbType, string connectionString)
	{
		this.dbType = dbType;
		this.connectionString = connectionString;
	}

	public async Task<IEnumerable<T>> ExecuteQueryAsync<T>(string query, object? param)
	{
		try
		{
			if (dbType == DbType.Oracle)
				using (OracleConnection connection = new OracleConnection(connectionString))
					return await connection.QueryAsync<T>(query, param);
			else if (dbType == DbType.Sql)
				using (SqlConnection connection = new SqlConnection(connectionString))
					return await connection.QueryAsync<T>(query, param);

			else throw new ArgumentException("dbtype not valid");
		}
		catch (Exception ex)
		{
			throw;
		}
	}

	public async Task<T> ExecuteFirstAsync<T>(string query, object? param)
	{
		try
		{
			if (dbType == DbType.Oracle)
				using (OracleConnection connection = new OracleConnection(connectionString))
					return await connection.QueryFirstOrDefaultAsync<T>(query, param);
			else if (dbType == DbType.Sql)
				using (SqlConnection connection = new SqlConnection(connectionString))
					return await connection.QueryFirstOrDefaultAsync<T>(query, param);

			else throw new ArgumentException("dbtype not valid");
		}
		catch (Exception ex)
		{
			throw;
		}
	}

	public async Task<T> ExecuteSingleAsync<T>(string query, object? param)
	{
		try
		{
			if (dbType == DbType.Oracle)
				using (OracleConnection connection = new OracleConnection(connectionString))
					return await connection.QuerySingleOrDefaultAsync<T>(query, param);
			else if (dbType == DbType.Sql)
				using (SqlConnection connection = new SqlConnection(connectionString))
					return await connection.QuerySingleOrDefaultAsync<T>(query, param);

			else throw new ArgumentException("dbtype not valid");
		}
		catch (Exception ex)
		{
			throw;
		}
	}
}
