using IBMProxy.JobBases.LogicProcessors;
using IBMProxy.Queues.HelperHandlers;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ORMProvider.Interfaces;
using System.Data;

namespace IBMProxy.Jobs.ESB
{
	public record ESBMsg(long StateCount, long Id, string CoId, string Message);
	public class ESBLogicProcessor : ServiceLogicProcessorTemplateMethod<ESBJobOptions>
	{
		#region properties & constructors

		private readonly ILogger<ESBLogicProcessor> _logger;
		private readonly DbConnectionOptions _dbConnectionOptions;
		private readonly IHandlerFinder _handlerFinder;
		private readonly ESBJobOptions _ESBJobOptions;
		private readonly IDataBaseEngineHandler _dataBaseEngineHandler;

		public ESBLogicProcessor(ILogger<ESBLogicProcessor> logger, DbConnectionOptions dbConnectionOptions, IHandlerFinder handlerFinder, ESBJobOptions eSBJobOptions, IDataBaseEngineHandler dataBaseEngineHandler)
		{
			_logger = logger;
			_dbConnectionOptions = dbConnectionOptions;
			_handlerFinder = handlerFinder;
			_ESBJobOptions = eSBJobOptions;
			_dataBaseEngineHandler = dataBaseEngineHandler;
		}

		#endregion

		public async override Task Process(object state)
		{
			var guid = Guid.NewGuid().ToString().Replace("-", "");
			using (LogContext.PushProperty("JobId", $"EsbToProxyResp"))
			{
				_logger.LogInformation($"id-{guid} EsbToProxyResp DoAct func started.");

				try
				{
					var handler = _handlerFinder.Find("Satna");
					if (handler == null)
					{
						_logger.LogError("Can NOT find find satna-esb queueHandler");
						return;
					}

					var now = DateTime.Now;
					var connectionString = _dbConnectionOptions.OracleConnections["ESBDB"].ConnectionString;

					var command = GetQuery();
					var response = await _dataBaseEngineHandler.ComputeAsync(command);
					if (!response.IsSuccess)
					{
						_logger.LogError("failed to fetch data from proxytocb");
						return;
					}

					if (string.IsNullOrEmpty(response.Body))
					{
						_logger.LogInformation("fetch result from proxytocb is empty");
						return;
					}

					var messages = response.Body.JsonDeserialize<List<ESBMsg>>();
					if (messages.Count == 0)
					{
						_logger.LogDebug("fetch result from proxytocb is empty");
						return;
					}


					foreach (var message in messages)
					{
						using (LogContext.PushProperty("JobId", $"{message.CoId}_EsbToProxyResp"))
						{

							if (handler.Send(message.Message, message.CoId))
							{
								_logger.LogInformation($"EsbToProxyResp with coId :{message.CoId} sent to queue");
								await InsertStateRecord(message.CoId, "Success");
							}
							else
							{
								_logger.LogError($"SomeThing went wrong in sending message - EsbToProxyResp. coId: {message.CoId}");
								if (message.StateCount >= _ESBJobOptions.MaxTryCount)
									await InsertStateRecord(message.CoId, "Failed");
								else
									await InsertStateRecord(message.CoId, "Processing");
							}
						}
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, $"id-{guid} - EsbToProxyResp: {ex.Message}");
				}
				_logger.LogInformation($"id-{guid} - EsbToProxyResp DoAction finished.");
			}
		}

		private async Task InsertStateRecord(string coId, string state)
		{
			var insertResp = await _dataBaseEngineHandler.ComputeAsync(BuildInserStateRecord(coId, state));
			if (!insertResp.IsSuccess)
				_logger.LogInformation($"failed to insert {state} state with coId :{coId} in db");
		}

		public DbRequestModel GetQuery()
		{
			var commandText = $@"SELECT * FROM (
									SELECT  count(*) AS StateCount ,t.ID, t.CORRELATION_ID as CoId, to_char(t.MESSAGE) as Message
                                    FROM PROXY_TO_CB t
									LEFT JOIN PROXY_TO_CB_STATUSES s ON t.CORRELATION_ID = s.CORRELATION_ID
									WHERE ((S.STATUS IS NULL) Or (S.STATUS <> 'Failed' AND S.STATUS <> 'Success')) AND (t.EXPIRATION_MESSAGE_DATE IS NULL OR t.EXPIRATION_MESSAGE_DATE  < SYSDATE)
									GROUP BY t.ID, t.CORRELATION_ID, to_char(t.MESSAGE)
									HAVING COUNT(*) <= {_ESBJobOptions.MaxTryCount})
								WHERE ROWNUM <= {_ESBJobOptions.DbCallTakeRecordEachTime}";

			return new DbRequestModel(
				"",
				"oracle",
				"dapper",
				"ESBDB",
				CommandType.Text,
				DbCommandOperator.QueryAsync.ToString(),
				commandText,
				_ESBJobOptions.DbCallTimeOut,
				null,
				null,
				null,
				_ESBJobOptions.DbCallMaxRetryCount,
				false,
				null
			);
		}

		public DbRequestModel BuildInserStateRecord(string CoId, string State)
		{
			var command = $@"INSERT INTO PROXY_TO_CB_STATUSES (ID, CORRELATION_ID, STATUS, INSERT_DATE) 
								VALUES (PROXY_TO_CB_STATUSES_SEQ.NEXTVAL,'{CoId}', '{State}' , SYSDATE)";

			return new DbRequestModel(
				"",
				"oracle",
				"dapper",
				"ESBDB",
				CommandType.Text,
				DbCommandOperator.ExecuteAsync.ToString(),
				command,
				_ESBJobOptions.DbCallTimeOut,
				null,
				null,
				null,
				_ESBJobOptions.DbCallMaxRetryCount,
				false,
				null
			);
		}
	}
}


// and rownum <= 1 order by Id Desc";

//var responses = context.ProxyToCBies
//	.Where(a => a.ExpirationMessageDateTime == null || a.ExpirationMessageDateTime < now)
//	.Where(w => w.RetryCount < _ESBJobOptions.MaxTryCount)
//	.Where(w => w.State == (int)ResponseState.ReadyToSend)
//.OrderBy(a => a.RetryCount).ToList();
////.Take(5).ToList();// _ESBJobOptions.MaxReversePerRunningJob

//_logger.LogInformation($"id-{guid} - EsbToProxyResp Count: {responses.Count()}");
//foreach (var response in responses)
//{
//	using (LogContext.PushProperty("JobId", $"{response.CorellationId}_EsbToProxyResp"))
//	{
//		response.RetryCount++;
//		if (handler.Send(response.Message, response.CorellationId))
//		{
//			response.State = (int)ResponseState.Success;
//			_logger.LogInformation($"EsbToProxyResp with coId :{response.CorellationId} sent to queue");
//		}
//		else
//		{
//			_logger.LogError($"SomeThing went wrong in sending message - EsbToProxyResp. coId: {response.CorellationId}");

//			if (response.RetryCount >= _ESBJobOptions.MaxTryCount)
//				response.State = (int)ResponseState.Failed;
//		}
//		await context.SaveChangesAsync();
//	}
//}
