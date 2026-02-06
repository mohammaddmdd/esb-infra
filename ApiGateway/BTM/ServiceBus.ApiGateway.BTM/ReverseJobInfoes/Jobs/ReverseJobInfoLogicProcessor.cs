using BTM.Domain.ReverseJobInfos;
using Castle.Components.DictionaryAdapter.Xml;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs
{
	public class ReverseJobInfoLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<ReverseJobInfoOptions, ReverseJobInfoLogicProcessor>
	{
		public ReverseJobInfoLogicProcessor(ILogger<ReverseJobInfoLogicProcessor> logger, TransactionsContext dbContext,
			NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler)
			: base(dbContext, nodeActiveRetainer, logger, activeMqHandler) { }


		public async override Task Process(object state)
		{
			var guid = Guid.NewGuid().ToString().Replace("-", "");
			using (LogContext.PushProperty("JobId", $"ReverseJobInfo"))
			{
				Logger.LogInformation($"id-{guid} RevJobInfo DoAct func started.");

				try
				{
					var now = DateTime.Now;
					var transactionReverses = DataContext.ReverseJobInfos
						.Where(a => a.ExpirationMessageDateTime == null || a.ExpirationMessageDateTime < now)
						.Where(w => w.RetryCount < _serviceOptions.MaxTryCount)
						.OrderBy(a => a.RetryCount)
						.Take(_serviceOptions.MaxReversePerRunningJob).ToList();

					Logger.LogInformation($"id-{guid} RevJobInfos Count: {transactionReverses.Count()}");

					List<Task> pendingMessages = new List<Task>();

					var expirationInMilliseconds = _serviceOptions.IntervalCoefficient * _serviceOptions.Interval;
					var startSignal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
					transactionReverses.ForEach(reverseObj =>
					{
						reverseObj.ExpirationMessageDateTime = DateTime.Now.AddMilliseconds(expirationInMilliseconds).AddSeconds(_serviceOptions.DatabaseAdditionalDelayTime);

						pendingMessages.Add(RunWithSignal(reverseObj, guid, expirationInMilliseconds, startSignal));
					});

					int affectedRows=await DataContext.SaveChangesAsync();
					Logger.LogInformation($"id-{guid} RevJobInfo updated records. affected rows: {affectedRows}");

					startSignal.SetResult(true);

					await Task.WhenAll(pendingMessages);
					Logger.LogInformation($"id-{guid} RevJobInfo all task completed.");

					//foreach (var reverseObj in transactionReverses)
					//{
					//	using (LogContext.PushProperty("JobId", $"{reverseObj.RequestId}_ReverseJobInfo"))
					//	{
					//		var expirationInMilliseconds = _serviceOptions.IntervalCoefficient * _serviceOptions.Interval;

					//		var message = BuildMessage(reverseObj, expirationInMilliseconds);

					//		var currentItem = DataContext.ReverseJobInfos.FirstOrDefault(a => a.Id == reverseObj.Id);
					//		if (currentItem != null)
					//			currentItem.ExpirationMessageDateTime = DateTime.Now.AddMilliseconds(expirationInMilliseconds).AddSeconds(_serviceOptions.DatabaseAdditionalDelayTime);
					//		await DataContext.SaveChangesAsync();

					//		if (!ActiveMqHandler.SendToQueue(message).Result)
					//		{
					//			Logger.LogError("SomeThing went wrong in sending message - reverseObjQueue", $"tranId- {reverseObj.TransactionId}");
					//			return;
					//		}

					//		Logger.LogInformation($"RevJobInfo with tranId :{reverseObj.TransactionId} sent to queue");
					//	}
					//}
				}
				catch (Exception ex)
				{
					Logger.LogError(ex, $"id-{guid} - RevJobInfoSrv: {ex.Message}");
				}
				Logger.LogInformation($"id-{guid} - RevJobInfoSrv DoAction finished.");
			}
		}

		private async Task RunWithSignal(ReverseJobInfo reverseObj, string guid, int expirationInMilliseconds, TaskCompletionSource<bool> start)
		{
			await start.Task.ConfigureAwait(false);

			await SendWithTimeout(reverseObj, guid, expirationInMilliseconds);
		}

		private async Task SendWithTimeout(ReverseJobInfo reverseObj, string guid, int expirationInMilliseconds)
		{
			var delayTask = Task.Delay(_serviceOptions.Timeout);
			var sendTask = SendMessageToQueue(reverseObj, guid, expirationInMilliseconds);

			if (await Task.WhenAny(sendTask, delayTask) == delayTask)
				Logger.LogError($"id-{guid} RevJobInfo Timeout occurred while sending message to queue. tid: {reverseObj.TransactionId}");
			else
				await sendTask; // Ensure any exceptions/cancellations are observed
		}

		private async Task SendMessageToQueue(ReverseJobInfo reverseObj, string guid, int expirationInMilliseconds)
		{
			using (LogContext.PushProperty("JobId", $"{reverseObj.RequestId}_ReverseJobInfo"))
			{
				Logger.LogInformation($"id-{guid} RevJobInfo sending to queue. tid: {reverseObj.TransactionId}");
				var message = BuildMessage(reverseObj, expirationInMilliseconds);
				if (!await ActiveMqHandler.SendToQueue(message))
					Logger.LogError($"id-{guid} RevJobInfo SomeThing went wrong in sending message - reverseObjQueue. tid: {reverseObj.TransactionId}");
				else
					Logger.LogInformation($"id-{guid} RevJobInfo sent to queue. tid: {reverseObj.TransactionId}");
			}
		}

		private SmallQueueMessage BuildMessage(ReverseJobInfo reverseObj, int expiration)
		{
			var ttl = TimeSpan.FromMilliseconds(expiration);

			return new SmallQueueMessage
			{
				TransactionId = reverseObj.TransactionId,
				MessageBody = new ReverseJobMessage() { TransactionId = reverseObj.TransactionId }.ToSafeJson(),
				QueueName = QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseJobs).QueueName,
				TimeToLive = ttl,
				TimeOut = ttl
			};
		}
	}
}