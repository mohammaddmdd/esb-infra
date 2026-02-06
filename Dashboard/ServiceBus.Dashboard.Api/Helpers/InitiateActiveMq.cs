using Apache.NMS;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ServiceBus.Dashboard.Api.Helpers;

public class InitiateActiveMq : IInitiateActiveMq
{
    private readonly ILogger<InitiateActiveMq> logger;
    private readonly IActiveMqDynamicHandler activeMqDynamicHandler;
    private readonly QueueConfiguration queueOption;
    private readonly IMemoryCache memoryCache;
    private readonly NodeControlManager nodeControlManager;
    private string responseQueueName;
    private readonly IWebHostEnvironment _hostingEnvironment;
    ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();

	public IReadOnlyCollection<string> ConsumerQueueNames => activeMqDynamicHandler.MessageConsumers.Select(m => ((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)((Apache.NMS.ActiveMQ.MessageConsumer)m.Value).ConsumerInfo.Destination).QueueName).Distinct().ToList();
	public InitiateActiveMq(
        ILogger<InitiateActiveMq> logger,
        IActiveMqDynamicHandler activeMqDynamicHandler,
        QueueConfiguration QueueOption,
        IMemoryCache memoryCache,
        IWebHostEnvironment hostingEnvironment,
        NodeControlManager nodeControlManager)
    {
        this.logger = logger;
        this.activeMqDynamicHandler = activeMqDynamicHandler;
        queueOption = QueueOption;
        this.memoryCache = memoryCache;
        this.nodeControlManager = nodeControlManager;
        _hostingEnvironment = hostingEnvironment;

        if (queueOption.EnableMultiWorkerProcess)
        {
            var nProcessID = Process.GetCurrentProcess().Id.ToString();
            responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;
        }
        else
            responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault();

    }

    public void Init()
    {
        activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(queueOption.SleepInBetweenRecoveryConnection);
        activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromSeconds(queueOption.MaxRecoveryTimeConnection);
        activeMqDynamicHandler.MaxRetryOnExepion = queueOption.MaxRetryOnExepion;
        activeMqDynamicHandler.AckMode = (AcknowledgementMode)queueOption.AcknowledgementMode;
        activeMqDynamicHandler.CreateShareConnection(queueOption.ConnectionUri, queueOption.QueueUserName, queueOption.QueuePassWord);
        nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, responseQueueName);

        for (int i = 0; i < queueOption.ConcurrentConsumers; i++)
        {
            var nameWithIndex = $"{responseQueueName}-{i}";

            activeMqDynamicHandler.CreateShareConnection(queueOption.ConnectionUri, queueOption.QueueUserName, queueOption.QueuePassWord, true, nameWithIndex);
            activeMqDynamicHandler.CreateSession(nameWithIndex, (AcknowledgementMode)queueOption.AcknowledgementMode, true);

            activeMqDynamicHandler.CreateConsumer(responseQueueName, delegate (IMessage message)
            {
                try
                {
                    message.Acknowledge();
                    if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                    {
                        logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                        return;
                    }
                    nodeControlManager.IncreaseRequestCount(nodeRequestCounter, responseQueueName);

                    var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
                    if (asyncMessageHelper != null)
                    {
                        memoryCache.Remove(message.NMSCorrelationID);
                        asyncMessageHelper.Message = message;
                        asyncMessageHelper.Trigger.Release();
                    }
                    else
                        logger.LogInformation($"NoMessage Found with CId: {message.NMSCorrelationID} - Message: {message}");
                    nodeControlManager.DecreaseRequestCount(nodeRequestCounter, responseQueueName);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"Exception occured:");
                    throw;
                }
            }, nameWithIndex, true);

            activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
        }
    }

    public void Release()
    {
        activeMqDynamicHandler.ReleaseAmqObjects(new List<string> { nodeControlManager.GetNodeKey(), responseQueueName });
    }

    private T GetMemoryCache<T>(string key)
    {
        try
        {
            return memoryCache.Get<T>(key);
        }
        catch (Exception ex)
        {
            logger.LogInformation(ex.Message);
        }

        return default(T);
    }

    private void CreateNCUQueue()
    {
        //if (!_options.Queues.Ard.Enabled && !_options.Job.Ard.Enabled)
        //    return;

        //var ackMode = (AcknowledgementMode)_options.Queues.Ard.AcknowledgementMode;
        //activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Deserialize(NodeControlManager.GetNodeKey(NodeType.).QueueName, ackMode);

        //if (_options.Job.Ard.Enabled)
        //    activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.Ard).QueueName, MsgDeliveryMode.NonPersistent, queueOption.EnableProducerHealthCheck);

        //if (_options.Queues.Ard.Enabled)
        //    activeMqDynamicHandler.CreateConsumer(QueueExecutorZoneManager.Get(ActiveMqQueueName.Ard).QueueName, delegate (IMessage message)
        //    {
        //        _ardListener.OnMessage(message);
        //    });
    }
}
