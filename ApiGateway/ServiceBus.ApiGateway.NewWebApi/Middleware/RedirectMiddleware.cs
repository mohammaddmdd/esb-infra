using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Infra;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Infra.Cache.JsonConverterStrategies;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{

    public class RedirectMiddleware
	{
		private readonly EsbRequestDelegate _next;
		private readonly ILogger _logger;
		private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;
		private readonly NodeControlManager nodeControlManager;

		public RedirectMiddleware(
			EsbRequestDelegate next,
			ILogger<RedirectMiddleware> logger,
			TransactionStorageTemporaryManager transactionStorageTemporaryManager,
			NodeControlManager nodeControlManager)
		{
			_next = next;
			_logger = logger;
			this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
			this.nodeControlManager = nodeControlManager;
		}

		public async Task Invoke(RequestContext httpContext, IRequestHandlerSync requestHandlerSync, IDispatcher dispatcher, IRequestManager requestManager)
		{
			using var activity = ObservabilityHelper.AddToTrace("RedirectMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			_logger.RedirectRequestStart();
			var postOperationsCalled = false;
			var requestResponse = (RequestResponseModel)httpContext.RequestResponse;
			var dispatcherMessage = new DispatcherMessage(httpContext, requestManager, _logger, transactionStorageTemporaryManager);
			dispatcherMessage.RequestNodeKey = nodeControlManager.GetNodeKey();

			dispatcherMessage.RequesterNodeStartDateTime = nodeControlManager.GetNodeDetail().StartProcessingDateTime;
			try
			{
				if (requestResponse.Module.RequestModuleApi.ModuleApiPreOperationSteps.AnyNotNull())
				{
					dispatcherMessage.BackUpSteps().InitSteps(requestResponse.Module.RequestModuleApi.ModuleApiPreOperationSteps, requestResponse.Module.RequestModuleApi.MediatorNamespace);
					requestResponse.EsbResponseMessage = await dispatcher.SendRequestToEndpointAsync(dispatcherMessage);
					dispatcherMessage.ClearSteps(clearRecordedSteps: true).RestoreSteps();
				}

				dispatcherMessage.InitBatchApiData()
					.BackUpSteps()
					.InitSteps(requestResponse.Module.RequestModuleApi.ModuleApiSteps, requestResponse.Module.RequestModuleApi.MediatorNamespace);

				requestResponse.EsbResponseMessage = await dispatcher.SendRequestToEndpointAsync(dispatcherMessage);

				if (requestResponse.Module.RequestModuleApi.ModuleApiPostOperationSteps.AnyNotNull() && (dispatcherMessage.FlowState || requestResponse.Module.RequestModuleApi.ForceExecPostOperations))
				{
					//dispatcherMessage
					//    .ClearSteps()
					//    .RestoreSteps()
					//    .InitSteps(requestResponse.Module.RequestModuleApi.ModuleApiPostOperationSteps, requestResponse.Module.RequestModuleApi.MediatorNamespace);

					dispatcherMessage
						.BackUpPostOperations()
						.BackUpSteps()
						.ClearSteps(clearRecordedSteps: true)
						.InitSteps(requestResponse.Module.RequestModuleApi.ModuleApiPostOperationSteps, requestResponse.Module.RequestModuleApi.MediatorNamespace);

					postOperationsCalled = true;

					var res = await dispatcher
						.SendRequestToEndpointAsync(dispatcherMessage);

					if (dispatcherMessage.OverrideResponse)
						requestResponse.EsbResponseMessage = res;
					else
						dispatcherMessage.RestorePostOperations();

					dispatcherMessage.ClearSteps(clearRecordedSteps: true).RestoreSteps();
				}
			}
			catch (Exception ex)
			{
				activity.AddActivityException(ex);

				requestResponse.EsbResponseTimes = ex.Data["EsbResponseTimes"]?.ToString();
				requestResponse.ProxyResponseTimes = ex.Data["ProxyResponseTimes"]?.ToString();

				if (requestResponse.Module.RequestModuleApi.ModuleApiPostOperationSteps.AnyNotNull() &&
					!postOperationsCalled &&
					requestResponse.Module.RequestModuleApi.ForceExecPostOperations)
				{
					try
					{
						dispatcherMessage
							.BackUpPostOperations()
							.ClearSteps(clearRecordedSteps: true)
							.RestoreSteps()
							.InitSteps(requestResponse.Module.RequestModuleApi.ModuleApiPostOperationSteps, requestResponse.Module.RequestModuleApi.MediatorNamespace);
						ResponseMessage res = null;
						try
						{
							res = await dispatcher
							.SendRequestToEndpointAsync(dispatcherMessage);
						}
						catch (Exception ex2)
						{
							activity.AddActivityException(ex2);

							if (dispatcherMessage.SkipOriginalException)
								throw;
						}

						if (dispatcherMessage.OverrideResponse)
							requestResponse.EsbResponseMessage = res;
						else throw;
					}
					catch (Exception ex2)
					{
						activity.AddActivityException(ex2);

						requestResponse.EsbResponseTimes = ex2.Data["EsbResponseTimes"]?.ToString();
						requestResponse.ProxyResponseTimes = ex2.Data["ProxyResponseTimes"]?.ToString();
						throw;
					}
				}
				else throw;
			}
			finally
			{
				if (ShouldProcessRecordStep(dispatcherMessage))
				{
					//Record RequestDetail
					dispatcherMessage.RecordRequestDetailData();

					//ToDo : Remove after test it and find bug
					var reqId1 = requestResponse.RequestId;
					var reqId2 = dispatcherMessage.RequestId;

					//Add RecordStepData to data storage
					await dispatcher.RecordApiStepData(
						dispatcherMessage.RequestId,
						dispatcherMessage.ModuleApiStepsData,
						new JsonSerializerSettings { Converters = { new TupleListConverter() } },
						dispatcherMessage.RecordStepDataRequestHeader!);
				}


				if ((!string.IsNullOrEmpty(dispatcherMessage.TransactionId) || dispatcherMessage.Transactions.Any()) && SystemSettings.QueueConfiguration.IsQueueEnable)
					await dispatcher.AddTrxListToQueue(dispatcherMessage);

				if (dispatcherMessage.IsServiceLevelTransaction)
				{
					_logger.LogWithState($"ServiceLevelTransaction Reverse: {dispatcherMessage.IsServiceLevelTransactionReverse}, output trx count: {dispatcherMessage.Transactions.Count}" , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
					httpContext.ServiceLevelTransactions = new(dispatcherMessage.Transactions);
					if (dispatcherMessage.IsServiceLevelTransactionReverse)
						httpContext.IsServiceLevelTransactionReverse = true;
				}
					

				dispatcherMessage.Dispose();
			}
		}

		#region Helper Methods 


		private static bool ShouldProcessRecordStep(DispatcherMessage message)
			=> !string.IsNullOrWhiteSpace(message.RecordStepDataRequestHeader) &&
			   message.ModuleApiStepsData is { Count: > 0 };

		#endregion
	}
}
