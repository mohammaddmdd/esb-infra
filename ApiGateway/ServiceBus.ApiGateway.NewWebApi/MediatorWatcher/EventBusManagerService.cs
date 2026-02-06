using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
using ServiceBus.ApiGateway.NewWebApi.Handler.EventBus;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.MediatorWatcher
{
    public class EventBusManagerService
    {
        private static readonly Timer Timer = new Timer(DoWork, null, Timeout.Infinite, 1000);
        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private static EventBusManagerContainer _eventBusManagerContainer;
        private static CustomConfigurationRoot _configuration;
        private static IEventProcessor _eventProcessor;
        private static long RunCount;
        private static ILoggerFactory _loggerFactory;
        private static NodeControlManager _nodeControlManager;
        public static ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();
        public static void Init(CustomConfigurationRoot configuration,
                                EventBusManagerContainer eventBusManagerContainer,
                                IEventProcessor eventProcessor,
                                ILoggerFactory loggerFactory,
                                NodeControlManager nodeControlManager)
        {
            using (LogContext.PushProperty(Constants.RequestId, $"EventBusManagerServiceRun: {RunCount}"))
            {
                try
                {
                    _configuration = configuration;
                    _eventProcessor = eventProcessor;
                    _loggerFactory = loggerFactory;
                    _nodeControlManager = nodeControlManager;
                    StaticLogger.Logger.Debug("EventBusManagerService running.");
                    _eventBusManagerContainer = eventBusManagerContainer;
                    var now = DateTime.Now;
                    var startTime = SystemSettings.EventBusOptions.WatcherStartTime;

                    nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Event, "Kafka");

                    if (TimeSpan.FromMilliseconds(SystemSettings.EventBusOptions.WatcherInterval).TotalDays >= 1)
                    {
                        var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                        startTime = now <= today ? today : today.AddDays(1);
                    }
                    else
                    {
                        var dayIntervalMinutes = TimeSpan.FromMilliseconds(SystemSettings.EventBusOptions.WatcherInterval).TotalMinutes;

                        if (now > startTime)
                        {
                            do
                            {
                                startTime = startTime.AddMinutes(dayIntervalMinutes);
                            }
                            while (startTime < now);
                        }
                        else
                        {
                            var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                            while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes)
                            {
                                startTime = startTime.Subtract(timeSpan);
                            }
                        }
                    }
                    var dueTime = (int)(startTime - DateTime.Now).TotalMilliseconds;
                    Timer.Change(dueTime, SystemSettings.EventBusOptions.WatcherInterval);
                }
                catch (Exception ex)
                {
                    StaticLogger.Logger.Error(ex, "EventBusManagerService Error.");
                    throw;
                }
            }
        }
        private static void DoWork(object state)
        {
            using (LogContext.PushProperty(Constants.RequestId, $"EventBusManagerServiceRun: {RunCount}"))
            {
                try
                {
                    StaticLogger.Logger.Debug("Try to execute EventBusManagerService.");

                    if (!_runningFlag)
                    {
                        RunningSemaphore.WaitOne();

                        if (_runningFlag)
                        {
                            RunningSemaphore.Release();
                            StaticLogger.Logger.Warning("Another Job is Running !!!??", "EventBusManagerService Job is in running state.");
                            return;
                        }

                        _runningFlag = true;
                        RunningSemaphore.Release();
                    }
                    else
                    {
                        StaticLogger.Logger.Warning("Another EventBusManagerService Job is Running !!!??", "EventBusManagerService Job is in running state.");
                        return;
                    }
                    StaticLogger.Logger.Debug($"EventBusManagerService is working.");
                    if (SystemSettings.EventBusOptions.Enabled && SystemSettings.EventBusOptions.ManagerServiceEnabled)
                    {
                        Task.Run(async () => await DoAction()).GetAwaiter().GetResult();
                    }
                    else
                    {
                        StaticLogger.Logger.Debug("EventBusManagerService is disable.");
                    }

                    StaticLogger.Logger.Debug("EventBusManagerService is finished.");
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();
                }
                catch (Exception ex)
                {
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();
                    StaticLogger.Logger.Error(ex, ex.Message);
                }
            }
        }

        private static async Task DoAction()
        {
            try
            {
                using (var context = BaseContext.CreateContext(new CurrentUser(), _configuration, _loggerFactory))
                {
                    var topics = context.EventBusTopics
                                       .Include(i => i.EventBusTopicModuleApis)
                                       .Include("EventBusTopicModuleApis.ModuleApi")
                                       .Include("EventBusTopicModuleApis.ModuleApi.Module")
                                       .Include("EventBusTopicModuleApis.WrapperMediator")
                                       .AsNoTracking().ToList();

                    if (topics == null || !topics.Any())
                    {
                        if (_eventBusManagerContainer.EventBusManagers.Any())
                        {
                            var deletedItems = _eventBusManagerContainer.EventBusManagers.Where(h => !topics.Any(q => q.Id.ToString() == h.TopicId)).ToList();
                            if (deletedItems.Any())
                                deletedItems.ForEach(d => _eventBusManagerContainer.RemoveManager(d.TopicId.ToString()));

                        }
                        else
                            StaticLogger.Logger.Debug("NoTopicDefined");
                    }
                    foreach (var topic in topics)
                    {
                        var startTime = SystemSettings.EventBusOptions.WatcherInterval;
                        var interval = DateTime.Now.AddMilliseconds(-startTime);  //(startTime - DateTime.Now);
                        var IsNew = topic.LastModifyDate.CompareTo(interval);
                        if (IsNew < 0)
                        {

                            var deletedItems = _eventBusManagerContainer.EventBusManagers.Where(t => !topics.Any(q => q.Id.ToString() == t.TopicId)).ToList();
                            if (deletedItems.Any())
                                deletedItems.ForEach(d => _eventBusManagerContainer.RemoveManager(d.TopicId.ToString()));

                            StaticLogger.Logger.Debug($"Topic: {topic.Name}, not changed.");
                            continue;
                        }
                        else
                        {
                            var manager = _eventBusManagerContainer.GetManager(topic.Id.ToString());
                            if (manager.ServerName != topic.Address || manager.TopicName != topic.Name || manager.Username != topic.UserName || manager.Password != topic.Password)
                            {
                                if (topic.Address == manager.ServerName)
                                {
                                    if (topic.EventBusTopicModuleApis.Any())
                                    {
                                        var listeners = new List<IEventListener>();
                                        foreach (var eventBusTopicModuleApi in topic.EventBusTopicModuleApis)
                                        {
                                            var listenerIntiModel = new EventListenerInitiateModel()
                                            {
                                                ModuleApi = eventBusTopicModuleApi.ModuleApi,
                                                TopicName = topic.Name,
                                                EventProcessor = _eventProcessor,
                                                GroupId = eventBusTopicModuleApi.Id.ToString(),
                                                WrapperMediator = eventBusTopicModuleApi.WrapperMediator,
                                                AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                                BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                                ElapsedBatchTime = TimeSpan.FromMilliseconds(eventBusTopicModuleApi.MaxBatchTime),
                                                IsBatch = eventBusTopicModuleApi.IsBatch,
                                                ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,

                                            };
                                            var listener = new EventListener(listenerIntiModel, _nodeControlManager);
                                            listeners.Add(listener);
                                        }
                                        _eventBusManagerContainer.TopicChanged(topic.Id.ToString(), topic.Name, topic.UserName, topic.Password, listeners, topic.ClientId, topic.UseSchemaRegistry);
                                        manager.TopicName = topic.Name;
                                    }
                                }
                                else
                                {
                                    if (topic.EventBusTopicModuleApis.Any())
                                    {
                                        var listeners = new List<IEventListener>();
                                        foreach (var eventBusTopicModuleApi in topic.EventBusTopicModuleApis)
                                        {
                                            var listenerIntiModel = new EventListenerInitiateModel()
                                            {
                                                ModuleApi = eventBusTopicModuleApi.ModuleApi,
                                                TopicName = topic.Name,
                                                EventProcessor = _eventProcessor,
                                                GroupId = eventBusTopicModuleApi.Id.ToString(),
                                                WrapperMediator = eventBusTopicModuleApi.WrapperMediator,
                                                AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                                BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                                ElapsedBatchTime = TimeSpan.FromMilliseconds(eventBusTopicModuleApi.MaxBatchTime),
                                                IsBatch = eventBusTopicModuleApi.IsBatch,
                                                ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,
                                            };
                                            listeners.Add(new EventListener(listenerIntiModel, _nodeControlManager));
                                        }

                                        _eventBusManagerContainer.ServerChanged(topic.Id.ToString(), topic.Address, topic.UserName, topic.Password, listeners, topic.ClientId, topic.UseSchemaRegistry);
                                    }
                                }
                            }

                            foreach (var eventBusTopicModuleApi in topic.EventBusTopicModuleApis)
                            {
                                if (eventBusTopicModuleApi.IsActive)
                                {
                                    if (!manager.CheckActive(eventBusTopicModuleApi.Id.ToString()))
                                    {
                                        // add new consumer to Handler 
                                        var listenerIntiModel = new EventListenerInitiateModel()
                                        {
                                            ModuleApi = eventBusTopicModuleApi.ModuleApi,
                                            TopicName = topic.Name,
                                            EventProcessor = _eventProcessor,
                                            GroupId = eventBusTopicModuleApi.GroupId,
                                            WrapperMediator = eventBusTopicModuleApi.WrapperMediator,
                                            AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                            BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                            ElapsedBatchTime = TimeSpan.FromMilliseconds(eventBusTopicModuleApi.MaxBatchTime),
                                            IsBatch = eventBusTopicModuleApi.IsBatch,
                                            ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,
                                        };
                                        var listener = new EventListener(listenerIntiModel, _nodeControlManager);


                                        var commandModel = new AddEventConsumerCommandModel()
                                        {
                                            AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                            BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                            BatchTime = eventBusTopicModuleApi.MaxBatchTime,
                                            EventBusHandler = manager.EventBusHandler,
                                            EventListener = listener,
                                            GrroupId = eventBusTopicModuleApi.GroupId,
                                            IsBatch = eventBusTopicModuleApi.IsBatch,
                                            ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,
                                            ServerAddress = topic.Address,
                                            TopicId = topic.Id.ToString(),
                                            TopicName = topic.Name,
                                            EventModuleApiId = eventBusTopicModuleApi.Id.ToString(),
                                            Password = topic.Password,
                                            Username = topic.UserName,
                                            ClientId = topic.ClientId,
                                            UseSchemaRegistry = topic.UseSchemaRegistry
                                        };

                                        Task.Run(async () =>
                                        {
                                            await _eventBusManagerContainer.AddConsumer(commandModel);
                                        }).GetAwaiter().GetResult();
                                    }
                                    if (manager.GroupIds.FirstOrDefault(g => g.Key == eventBusTopicModuleApi.Id.ToString()).Value != eventBusTopicModuleApi.GroupId ||
                                        eventBusTopicModuleApi.AcknowledgementStrategy != manager.GetAcknowledgementStrategy(eventBusTopicModuleApi.Id.ToString())
                                        || eventBusTopicModuleApi.IsBatch != manager.IsBatchConsumer(eventBusTopicModuleApi.Id.ToString())
                                        || eventBusTopicModuleApi.ProcessStrategy != manager.GetProcessStrategy(eventBusTopicModuleApi.Id.ToString())
                                        || eventBusTopicModuleApi.MaxBatchCount != manager.GetBatchCount(eventBusTopicModuleApi.Id.ToString())
                                        || eventBusTopicModuleApi.MaxBatchTime != manager.GetBatchTime(eventBusTopicModuleApi.Id.ToString()))
                                    {
                                        // update ack strategy 
                                        manager.RemoveConsumer(eventBusTopicModuleApi.Id.ToString());
                                        var listenerIntiModel = new EventListenerInitiateModel()
                                        {
                                            ModuleApi = eventBusTopicModuleApi.ModuleApi,
                                            TopicName = topic.Name,
                                            EventProcessor = _eventProcessor,
                                            GroupId = eventBusTopicModuleApi.GroupId,
                                            WrapperMediator = eventBusTopicModuleApi.WrapperMediator,
                                            AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                            BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                            ElapsedBatchTime = TimeSpan.FromMilliseconds(eventBusTopicModuleApi.MaxBatchTime),
                                            IsBatch = eventBusTopicModuleApi.IsBatch,
                                            ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,
                                        };
                                        var listener = new EventListener(listenerIntiModel, _nodeControlManager);
                                        var commandModel = new AddEventConsumerCommandModel()
                                        {
                                            AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy,
                                            BatchCount = eventBusTopicModuleApi.MaxBatchCount,
                                            BatchTime = eventBusTopicModuleApi.MaxBatchTime,
                                            EventBusHandler = manager.EventBusHandler,
                                            EventListener = listener,
                                            GrroupId = eventBusTopicModuleApi.GroupId,
                                            IsBatch = eventBusTopicModuleApi.IsBatch,
                                            ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy,
                                            ServerAddress = topic.Address,
                                            TopicId = topic.Id.ToString(),
                                            TopicName = topic.Name,
                                            EventModuleApiId = eventBusTopicModuleApi.Id.ToString(),
                                            Password = topic.Password,
                                            Username = topic.UserName
                                        };
                                        Task.Run(async () =>
                                        {
                                            await _eventBusManagerContainer.AddConsumer(commandModel);
                                        }).GetAwaiter().GetResult();
                                    }
                                }
                                else
                                {
                                    // check it was active or not 
                                    if (manager.CheckActive(eventBusTopicModuleApi.Id.ToString()))
                                    {
                                        manager.RemoveConsumer(eventBusTopicModuleApi.Id.ToString());
                                        manager.IsActive.Remove(eventBusTopicModuleApi.Id.ToString());
                                    }
                                }

                                // deleted apis 
                                var deletedItems = manager.GroupIds.Where(g => !topic.EventBusTopicModuleApis.Any(e => e.Id.ToString() == g.Key)).ToList();
                                if (deletedItems.Any())
                                    deletedItems.ForEach(deletedItem => manager.RemoveConsumer(deletedItem.Key));

                            }
                            if (!topic.EventBusTopicModuleApis.Any())
                            {
                                var deletedItems = manager.GroupIds.Where(g => !topic.EventBusTopicModuleApis.Any(e => e.Id.ToString() == g.Key)).ToList();
                                if (deletedItems.Any())
                                    deletedItems.ForEach(deletedItem => { manager.RemoveConsumer(deletedItem.Key); });
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "Excption occured in DoAction,EventBusManagerService");
            }
        }
    }
}