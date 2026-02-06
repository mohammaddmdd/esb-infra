using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;
using ServiceBus.ORMProvider.Dapper.Models;
using ServiceBus.ORMProvider.Dapper.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using System.Text.Json;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ORMProvider.Observability;

namespace ServiceBus.ORMProvider.Dapper
{
	public class DapperHandler : BaseDapper, IDapperHandler
	{
		private readonly ObservabilityConfigurations _obsvConfigs;

		public DapperHandler(ILogger<DapperHandler> logger, IOptions<ObservabilityConfigurations> obsvConfigs) : base(logger)
		{
			_obsvConfigs = obsvConfigs.Value;
		}

		public async Task<IQueueResponseModel> RunAsync(IDbConnection connection, IDbRequestModel requestDb)
		{
			if (ObservabilityHelper.IsServiceEnable)
			{
				RegisterActivity(connection, requestDb);
			}

			Logger.LogTrace($"Dapper RunAsync Operator:{requestDb.CommandOperator} - timeOut:{requestDb.TimeOut}");
			IQueueResponseModel response = null;
			try
			{
				switch (requestDb.CommandOperator)
				{
					case "executeasynclist":
						{
							var result = await ExecuteAsync(connection, requestDb.CommandText, requestDb.ParamList, requestDb.TimeOut, requestDb.CommandType);
							response = QueueResponseModel.CreateSuccessModel(result);
							break;
						}
					case "executeasync":
						{
							var result = await ExecuteAsync(connection, requestDb.CommandText, requestDb.Parameters, requestDb.TimeOut, requestDb.CommandType);
							response = QueueResponseModel.CreateSuccessModel(result);
							break;
						}
					case "executescalarasync":
						{
							var result = await ExecuteScalarAsync(connection, requestDb.CommandText, requestDb.Parameters, requestDb.TimeOut, requestDb.CommandType);
							response = QueueResponseModel.CreateSuccessModel(result);
							break;
						}
					case "executescalarasyncdynamicparams":
						{
							var result = await ExecuteScalarAsync(connection, requestDb.CommandText, requestDb.DynamicParameters, requestDb.TimeOut, requestDb.CommandType);
							response = QueueResponseModel.CreateSuccessModel(result);
							break;
						}
					case "queryasync":
						{
							var result = await QueryAsync(connection, requestDb.CommandText, requestDb.Parameters, requestDb.TimeOut, requestDb.CommandType);
							response = QueueResponseModel.CreateSuccessModel(result);
							break;
						}

					case "executeasynctransaction":
						{

							var result = await ExecuteAsyncTransaction(connection, requestDb.CommandText, requestDb.ParamList, requestDb.TimeOut, requestDb.CommandType);
							response = QueueResponseModel.CreateSuccessModel(result);
							break;
						}
				}
			}
			catch (ExternalException ex)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $"Error dapper RunAsync -- {ex.Message}");
				throw;
			}

			return response;
		}

		private void RegisterActivity(IDbConnection connection, IDbRequestModel requestD)
		{
			using var activity = ObservabilityHelper.AddToTrace("dapper db request", ActivityKind.Internal, ActivityPriority.Medium);

			if (activity == null)
				return;

			activity.SetActivityTag("db.name", connection.Database);
			activity.SetActivityTag("db.ConnectionString", connection.ConnectionString);
			activity.SetActivityTag("db.ConnectionTimeout", connection.ConnectionTimeout);
			activity.SetActivityTag("db.ConnectionState", connection.State);
			activity.SetActivityTag("request.CommandOperator", requestD.CommandOperator);
			activity.SetActivityTag("request.CommandType", requestD.CommandType);
			activity.SetActivityTag("request.ConnectionName", requestD.ConnectionName);
			activity.SetActivityTag("request.DbKind", requestD.DbKind);
			activity.SetActivityTag("request.MaxRetryCount", requestD.MaxRetryCount);
			activity.SetActivityTag("request.RequestId", requestD.RequestId);
			activity.SetActivityTag("request.RetryCount", requestD.RetryCount);
			activity.SetActivityTag("request.TimeOut", requestD.TimeOut);
			activity.SetActivityTag("request.UseInternalConnectionPool", requestD.UseInternalConnectionPool);
			activity.SetActivityTag("request.UseSingletonConnection", requestD.UseSingletonConnection);
			activity.SetActivityTag("request.ParamList", JsonSerializer.Serialize(requestD.ParamList));
			activity.SetActivityTags(requestD.Parameters, tagsKeyPrefix: "request.");

			if (_obsvConfigs.ShowDbQueryText)
			{
				activity.SetActivityTag("request.CommandText", requestD.CommandText);
				activity.SetActivityTags(requestD.DynamicParameters, tagsKeyPrefix: "request.");
			}
		}
	}
}
