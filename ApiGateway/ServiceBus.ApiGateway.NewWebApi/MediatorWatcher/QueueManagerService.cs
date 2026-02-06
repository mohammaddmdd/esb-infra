using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.Zookeeper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.MediatorWatcher
{
	public static class QueueManagerService
	{
		private static readonly Timer Timer = new Timer(DoWork, null, Timeout.Infinite, 1000);
		private static bool _runningFlag;
		private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
		private static IActiveMqHandlerContainer _handlerContainer;
		private static CustomConfigurationRoot _configuration;
		private static long RunCount;
		private static ILoggerFactory _loggerFactory;
		public static DateTime UpdateDateTime = DateTime.Now;
		private static NodeControlManager _nodeControlManager;
		private static IConfiguration _appsetting;

		public static void Init(CustomConfigurationRoot configuration, IActiveMqHandlerContainer handlerContainer, ILoggerFactory loggerFactory, NodeControlManager nodeControlManager, IConfiguration appsetting)
		{
			_configuration = configuration;
			_loggerFactory = loggerFactory;
			_handlerContainer = handlerContainer;
			_nodeControlManager = nodeControlManager;
			_appsetting = appsetting;

			if (!SystemSettings.RequestManagerOptions.EnableEmbededActiveMq)
				StartDoWork();
		}

		public static void StartDoWork()
		{
			using (LogContext.PushProperty(Constants.RequestId, $"QueueManagerServiceRun: {RunCount}"))
			{
				try
				{
					StaticLogger.Logger.Debug("QueueManagerService running.");
					Task.Run(() => InitiateAllQueues());

					var now = DateTime.Now;
					var startTime = SystemSettings.QueueRequestOptions.QueueWatcherStartTime;

					if (TimeSpan.FromMilliseconds(SystemSettings.QueueRequestOptions.QueueWatcherInterval).TotalDays >= 1)
					{
						var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
						startTime = now <= today ? today : today.AddDays(1);
					}
					else
					{
						var dayIntervalMinutes = TimeSpan.FromMilliseconds(SystemSettings.QueueRequestOptions.QueueWatcherInterval).TotalMinutes;

						if (now > startTime)
						{
							do
								startTime = startTime.AddMinutes(dayIntervalMinutes);
							while (startTime < now);
						}
						else
						{
							var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
							while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes)
								startTime = startTime.Subtract(timeSpan);
						}
					}
					var dueTime = (int)(startTime - DateTime.Now).TotalMilliseconds;
					if (dueTime <= 1)
					{
						StaticLogger.Logger.Error($"Duetime is not valid. dueTime: {dueTime}, startTime: {startTime}, now: {now}, Datetime.Now: {DateTime.Now}");
						dueTime = 1000;
					}

					Timer.Change(dueTime, SystemSettings.QueueRequestOptions.QueueWatcherInterval);
				}
				catch (Exception ex)
				{
					StaticLogger.Logger.Error(ex, "QueueManagerService Error.");
					//throw;
				}
			}
		}

		private static void DoWork(object state)
		{
			try
			{
				using (LogContext.PushProperty(Constants.RequestId, $"QueueManagerServiceRun: {RunCount}"))
				{
					StaticLogger.Logger.Debug("Try to execute QueueManagerService.");
					if (!_runningFlag)
					{
						RunningSemaphore.WaitOne();

						if (_runningFlag)
						{
							RunningSemaphore.Release();
							StaticLogger.Logger.Debug("Another Job is Running !!!??", "QueueManagerService Job is in running state.");
							return;
						}

						_runningFlag = true;
						RunningSemaphore.Release();
					}
					else
					{
						StaticLogger.Logger.Debug("Another QueueManagerService Job is Running !!!??", "QueueManagerService Job is in running state.");
						return;
					}

					StaticLogger.Logger.Debug($"QueueManagerService is working.");

					if (SystemSettings.QueueRequestOptions.EnableQueueRequest && SystemSettings.QueueRequestOptions.QueueManagerServiceEnabled)
						Task.Run(async () => await DoAction()).GetAwaiter().GetResult();
					else
						StaticLogger.Logger.Debug("QueueManagerService is disable.");

					StaticLogger.Logger.Debug("QueueManagerService is finished.");
					RunningSemaphore.WaitOne();
					_runningFlag = false;
					RunningSemaphore.Release();
				}
			}
			catch (Exception ex)
			{
				RunningSemaphore.WaitOne();
				_runningFlag = false;
				RunningSemaphore.Release();
				StaticLogger.Logger.Error(ex, ex.Message);
			}
		}
		private static async Task DoAction()
		{
			try
			{
				RunCount++;
				if (_nodeControlManager.IsProcessingLocked())
				{
					StaticLogger.Logger.Debug("QueueManagerService DoAction locked");
				}
				else
				{
					using (var context = BaseContext.CreateContext(new CurrentUser(), _configuration, _loggerFactory))
					{
						var queues = context.AMQueues.Include(s => s.AMQueueNodes).ThenInclude(s => s.Node).ToList();
						if (queues == null || !queues.Any())
						{
							Cleanup(queues);
							return;
						}

						queues.ForEach(FixQueueZookeeperConfig);

						RevomveDeletedQueues(queues);
						await UpdateModifiedQueues(queues);

						//if (context.ChangeTracker.HasChanges())
						//	await context.SaveChangesAsync();
					}
				}
			}
			catch (Exception ex)
			{
				StaticLogger.Logger.Error(ex, "Excption occured in DoAction,QueueManagerService");
			}
		}

		private async static Task UpdateModifiedQueues(List<Core.Business.Entities.AMQueue> queues)
		{
			try
			{
				var tasks = new List<Task<(Guid, bool)>>();

				var updatedQueues = queues.Where(a => a.LastModifiedDate > UpdateDateTime).ToList();
				foreach (var queue in updatedQueues)
				{
					if (_handlerContainer.IncomingQueueHandlers.ContainsKey(queue.Id.ToString()))
					{
						StaticLogger.Logger.Debug($"queue-in:{queue.InBondQueueName} - exist");

						_handlerContainer.Delete(new List<string> { queue.Id.ToString() });

						if (!string.Equals(_nodeControlManager.GetNodeInfo().zone.QueueName, queue.ExecutorZone, StringComparison.InvariantCultureIgnoreCase))
							continue;

						if (queue.AMQueueNodes.Count() > 0 &&
							!queue.AMQueueNodes.Any(s => s.Node.Ip == _nodeControlManager.GetIpAddress()))
							continue;

						tasks.Add(Task.Run(() => _handlerContainer.AddQueue(queue)));
					}
					else if (queue.Enabled)
					{
						StaticLogger.Logger.Debug($"queue-in:{queue.InBondQueueName} - enable");

						if (!string.Equals(_nodeControlManager.GetNodeInfo().zone.QueueName, queue.ExecutorZone, StringComparison.InvariantCultureIgnoreCase))
							continue;

						if (queue.AMQueueNodes.Count() > 0 &&
							!queue.AMQueueNodes.Any(s => s.Node.Ip == _nodeControlManager.GetIpAddress()))
							continue;

						tasks.Add(Task.Run(() => _handlerContainer.AddQueue(queue)));
					}
					else
						StaticLogger.Logger.Debug("No change detected");

					if (UpdateDateTime < queue.LastModifiedDate)
						UpdateDateTime = queue.LastModifiedDate;

				}

				var results = await Task.WhenAll(tasks);
				foreach (var result in results)
					if (!result.Item2)
					{
						queues.First(a => a.Id == result.Item1).LastModifiedDate = DateTime.Now;
					}
			}
			catch (Exception ex)
			{
				StaticLogger.Logger.Error(ex, "Excption occured in UpdateModifiedQueues,QueueManagerService");
			}
		}

		private static void RevomveDeletedQueues(List<Core.Business.Entities.AMQueue> queues)
		{
			var deletedItems = _handlerContainer.IncomingQueueHandlers
									.Where(h => !queues.Any(q => q.Id.ToString() == h.Key) && !h.Value.IsConfigBase)
									.Select(h => h.Key)
									.ToList();
			if (deletedItems.Any())
				_handlerContainer.Delete(deletedItems);
		}

		private static void Cleanup(List<Core.Business.Entities.AMQueue> queues)
		{
			if (!_handlerContainer.IncomingQueueHandlers.Any())
			{
				StaticLogger.Logger.Debug("NoInputQDefined");
				return;
			}

			var deletedItems = _handlerContainer.IncomingQueueHandlers
				.Where(h => !queues.Any(q => q.Id.ToString() == h.Key) && !h.Value.IsConfigBase)
				.Select(h => h.Key)
				.ToList();

			if (deletedItems.Any())
				_handlerContainer.Delete(deletedItems);

		}

		//private static bool IsQueueChanged(Core.Business.Entities.AMQueue queue, IncomingQueueHandler queueHandler)
		//{
		//    return
		//        queue.MaxIncomingRequestCheckingInterval != queueHandler.MaxIncomingRequestCheckingInterval ||
		//        queue.MaxIncomingRequestCount != queueHandler.MaxIncomingRequestCount ||
		//        queue.IsBatch != queueHandler.IsBatch ||
		//        queue.MaxCount != queueHandler.MaxCount ||
		//        queue.AcknowledgementStrategy != queueHandler.AckStrategy ||
		//        queue.MaxTime != queueHandler.MaxTime ||
		//        queue.InEndPointAddress != queueHandler.ConsumerConnection ||
		//        queue.InPassword != queueHandler.ConsumerPassword ||
		//        queue.InUserName != queueHandler.ConsumerUsername ||
		//        queue.InBondQueueName != queueHandler.ConsumerQueueName ||
		//        (int)queue.AcknowledgementMode != (int)queueHandler.Acknowledgement ||
		//        queue.ConcurrentConsumerCount != queueHandler.ConsumerConcurrentCount ||
		//        queue.CorrellationName != queueHandler.CoRelationName ||
		//        queue.Enabled != queueHandler.IsActive ||

		//        queue.OutEndPointAddress != queueHandler.ProducerConnection ||
		//        queue.OutPassword != queueHandler.ProducerPassword ||
		//        queue.OutUserName != queueHandler.ProducerUsername ||
		//        queue.OutBondQueueName != queueHandler.ProducerQueueName ||
		//        (int)queue.MsgDeliveryMode != (int)queueHandler.MsgDelivery;
		//}

		public async static Task InitiateAllQueues()
		{
			try
			{
				_handlerContainer.AddConfigBaseDlq();

				using (var context = BaseContext.CreateContext(new CurrentUser(), _configuration, _loggerFactory))
				{
					var queues = context.AMQueues.Include(s => s.AMQueueNodes).ThenInclude(s => s.Node).ToList();
					if (queues == null || !queues.Any())
						StaticLogger.Logger.Debug("NoInputQDefined");
					else
					{
						var tasks = new List<Task<(Guid, bool)>>();

						foreach (var queue in queues.Where(a => a.Enabled))
						{
							FixQueueZookeeperConfig(queue);

							if (!string.Equals(_nodeControlManager.GetNodeInfo().zone.QueueName, queue.ExecutorZone,StringComparison.InvariantCultureIgnoreCase))
								continue;

							if (queue.AMQueueNodes.Count() > 0 &&
								!queue.AMQueueNodes.Any(s => s.Node.Ip == _nodeControlManager.GetIpAddress()))
								continue;

							tasks.Add(Task.Run(() => _handlerContainer.AddQueue(queue)));
						}

						var results = await Task.WhenAll(tasks);
						foreach (var result in results)
							if (!result.Item2)
							{
								var failtQueue = queues.First(a => a.Id == result.Item1);
								failtQueue.LastModifiedDate = DateTime.Now;
							}

						//if (context.ChangeTracker.HasChanges())
						//    await context.SaveChangesAsync();
					}
				}
			}
			catch (Exception ex)
			{
				StaticLogger.Logger.Error(ex, "AmqFirstRunExc");

			}

		}

		private static void FixQueueZookeeperConfig(Core.Business.Entities.AMQueue queue)
		{
			if (!queue.InEndPointAddress.ToLower().Contains("tcp://"))
			{
				queue.InUserName = _appsetting.GetSection($"IOQueues:{queue.InEndPointAddress}:Username").Get<string>();
				queue.InPassword = _appsetting.GetSection($"IOQueues:{queue.InEndPointAddress}:Password").Get<string>();
				queue.InEndPointAddress = _appsetting.GetSection($"IOQueues:{queue.InEndPointAddress}:Url").Get<string>();

				queue.OutUserName = _appsetting.GetSection($"IOQueues:{queue.OutEndPointAddress}:Username").Get<string>();
				queue.OutPassword = _appsetting.GetSection($"IOQueues:{queue.OutEndPointAddress}:Password").Get<string>();
				queue.OutEndPointAddress = _appsetting.GetSection($"IOQueues:{queue.OutEndPointAddress}:Url").Get<string>();
			}
		}
	}
}
