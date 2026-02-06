using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using Dapper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ORMProvider.Interfaces;

namespace ServiceBus.ApiGateway.BTM.EndpointLogs.Listeners
{
    public class EndpointLogsListener : IMessageListener<EndpointLogsListener>
    {
        private readonly ILogger<EndpointLogsListener> _logger;
        public readonly IServiceProvider _serviceProvider;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly NodeControlManager nodeControlManager;

        private Task BatchConsumer { get; set; }
        private readonly Configs.Options _configsOptions;
        private List<IMessage> Batchmessages { get; set; } = new List<IMessage> { };

        public EndpointLogsListener(ILogger<EndpointLogsListener> logger,
            IServiceProvider serviceProvider,
            Configs.Options options,
            IDataBaseEngineHandler dataBaseEngineHandler,
            NodeControlManager nodeControlManager
            )
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            this.nodeControlManager = nodeControlManager;
            _configsOptions = options;
        }


        public void Init(IMessageConsumer consumer)
        {
            BatchConsumer = new Task(async () =>
            {
                try
                {
                    ConcurrentStack<bool> nodeRequestCounter = new();
                    nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, $"{_configsOptions.Queues.EndpointLogs.ListenQueueName}");
                    Stopwatch watcher = Stopwatch.StartNew();
                    while (true)
                    {
                        if (nodeControlManager.IsProcessingLocked())
                        {
                            _logger.LogInformation($"ReverseTransactions - Locked");
                            break;
                        }
                        else
                        {
                            while (watcher.ElapsedMilliseconds < _configsOptions.Queues.EndpointLogs.MaxTime &&
                               _configsOptions.Queues.EndpointLogs.PersistCount > Batchmessages.Count)
                            {
                                var message = consumer.Receive(TimeSpan.FromMilliseconds(_configsOptions.Queues.EndpointLogs.WaitForReciveMessage));
                                if (message != null)
                                {
                                    if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                                    {
                                        message.Acknowledge();
                                        _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                                        continue;
                                    }

                                    nodeControlManager.IncreaseRequestCount(nodeRequestCounter, $"{_configsOptions.Queues.EndpointLogs.ListenQueueName}");

                                    try
                                    {
                                        Batchmessages.Add(message);
                                        message.Acknowledge();
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogWarning(ex, $"ErrInReceiveMessageFrom: {_configsOptions.Queues.EndpointLogs.ListenQueueName}.");
                                        await Task.Delay(_configsOptions.Queues.EndpointLogs.ReConnectionDelay);
                                    }
                                }

                                if (nodeControlManager.IsProcessingLocked())
                                    break;
                            }
                            if (Batchmessages.Any())
                            {
                                Persist(Batchmessages);
                                nodeControlManager.DecreaseRequestCount(nodeRequestCounter, $"{_configsOptions.Queues.EndpointLogs.ListenQueueName}", Batchmessages.Count);
                                Batchmessages.Clear();
                            }
                        }
                        watcher.Restart();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "ExcInListenToQForReceiveMessages");
                }
            });
            BatchConsumer.Start();
        }

        public void OnMessage(IMessage message)
        {
            throw new NotImplementedException();
        }

        private void Persist(List<IMessage> messages)
        {
            try
            {
                _logger.LogDebug($"Try to Persist EndpointLogs. Count: {messages.Count}");
                var logParams = new List<DynamicParameters>();
                foreach (var message in messages)
                {
                    var textmessage = message as ITextMessage;
                    var endpointLog = textmessage.Text.JsonDeserialize<EndPointLogsModel>();
                    logParams.Add(EndpointLogsRequest.create(endpointLog));
                }

                var query = DbRequestModel
                   .CreateEndPointLogs(
                     requestId: logParams.First().Get<string>("RequestId"),
                     connectionName: "ESBDB",
                     timeOut: 120,
                     maxRetryCount: 2,
                     paramList: logParams.ToList<object>(),
                     dbKind: _configsOptions.DbType, //DbKind.Sql.ToString(), 
                     commandOperator: DbCommandOperator.ExecuteAsyncList,
                     useSingletonConnection: !_configsOptions.Queues.EndpointLogs.UseConnectionPool);

                var res = _dataBaseEngineHandler.ComputeAsync(query);

                _logger.LogDebug($"Persist EndpointLogs Finished. res: {res}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Persist EndpointLogs. Error: {ex.Message}.");
            }
        }
    }
}

