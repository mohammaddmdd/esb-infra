
using IBMProxy.JobBases.LogicProcessors;
using IBMProxy.Queues.HelperHandlers;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Data;

namespace IBMProxy.Jobs.Core
{
    public class CoreLogicProcessor : ServiceLogicProcessorTemplateMethod<CoreJobOptions>
    {
		#region properties & constructors

        private readonly ILogger<CoreLogicProcessor> _logger;
		private readonly DbConnectionOptions _dbConnectionOptions;
		private readonly IHandlerFinder _handlerFinder;
		private readonly CoreJobOptions _coreJobOptions;

		public CoreLogicProcessor(ILogger<CoreLogicProcessor> logger, DbConnectionOptions dbConnectionOptions, IHandlerFinder handlerFinder, CoreJobOptions coreJobOptions)
		{
			_logger = logger;
			_dbConnectionOptions = dbConnectionOptions;
			_handlerFinder = handlerFinder;
			_coreJobOptions = coreJobOptions;
		}

		#endregion

		public async override Task Process(object state)
        {
			//todo:  rewrite with dapper 


			//var guid = Guid.NewGuid().ToString().Replace("-", "");
			//using (LogContext.PushProperty("JobId", $"CoreToProxyResp"))
			//{
			//	_logger.LogInformation($"id-{guid} CoreToProxyResp DoAct func started.");

			//	try
			//	{
			//		var handler = _handlerFinder.Find("Satna");
			//		if (handler == null)
			//		{
			//			_logger.LogError("Can NOT find find satna-core queueHandler");
			//			return;
			//		}
					
			//		var now = DateTime.Now;
			//		var connectionString = _dbConnectionOptions.OracleConnections["CoreDB"].ConnectionString;
			//		using (var context = new Core_SatnaContext(connectionString))
			//		{
			//			var responses = context.ProxyToCBies
			//				.Where(a => a.ExpirationMessageDateTime == null || a.ExpirationMessageDateTime < now)
			//				.Where(w => w.RetryCount < _coreJobOptions.MaxTryCount)
			//				.Where(w => w.State == (int)ResponseState.ReadyToSend)
			//			.OrderBy(a => a.RetryCount).ToList();
			//			//.Take(5).ToList();// _coreJobOptions.MaxReversePerRunningJob

			//			_logger.LogInformation($"id-{guid} - CoreToProxyResp Count: {responses.Count()}");
			//			foreach (var response in responses)
			//			{
			//				using (LogContext.PushProperty("JobId", $"{response.CorellationId}_CoreToProxyResp"))
			//				{
			//					response.RetryCount++;
			//					if (handler.Send(response.Message, response.CorellationId))
			//					{
			//						response.State = (int)ResponseState.Success;
			//						_logger.LogInformation($"CoreToProxyResp with coId :{response.CorellationId} sent to queue");
			//					}
			//					else
			//					{
			//						_logger.LogError($"SomeThing went wrong in sending message - CoreToProxyResp. coId: {response.CorellationId}");

			//						if (response.RetryCount >= _coreJobOptions.MaxTryCount)
			//							response.State = (int)ResponseState.Failed;
			//					}
			//					await context.SaveChangesAsync();
			//				}
			//			}

			//		}
			//	}
			//	catch (Exception ex)
			//	{
			//		_logger.LogError(ex, $"id-{guid} - CoreToProxyResp: {ex.Message}");
			//	}
			//	_logger.LogInformation($"id-{guid} - CoreToProxyResp DoAction finished.");
			//}
		}
	}
}