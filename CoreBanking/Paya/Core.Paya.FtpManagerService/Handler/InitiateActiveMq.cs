using Apache.NMS;
using Core.Paya.DataContext.EF;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Core.Paya.FtpManagerService.Handler
{
    public class InitiateActiveMq : IInitiateActiveMq
    {
        private readonly ILogger<InitiateActiveMq> _logger;
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly QueueConfiguration _queueOption;
        private readonly IMemoryCache _memoryCache;
        private readonly NodeControlManager nodeControlManager;
        private string responseQueueName;
        ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();

        public InitiateActiveMq(ILogger<InitiateActiveMq> logger,
                                IActiveMqDynamicHandler activeMqDynamicHandler,
                                IWebHostEnvironment hostingEnvironment,
                                QueueConfiguration QueueOption,
                                IMemoryCache memoryCache,
                                NodeControlManager nodeControlManager)//, IActiveMqHandlerContainer handlerContainer
        {
            this.nodeControlManager = nodeControlManager;
            _logger = logger;
            _activeMqDynamicHandler = activeMqDynamicHandler;
            _hostingEnvironment = hostingEnvironment;
            _queueOption = QueueOption;
            _memoryCache = memoryCache;

            if (_queueOption.EnableMultiWorkerProcess)
            {
                var nProcessID = Process.GetCurrentProcess().Id.ToString();
                responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;

            }
            else
                responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault();
        }

        public void Init()
        {
            nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, responseQueueName);

            _activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(_queueOption.SleepInBetweenRecoveryConnection);
            _activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromMilliseconds(_queueOption.MaxRecoveryTimeConnection);
            _activeMqDynamicHandler.MaxRetryOnExepion = _queueOption.MaxRetryOnExepion;

            _activeMqDynamicHandler.AckMode = (AcknowledgementMode)_queueOption.AcknowledgementMode;
            _activeMqDynamicHandler.MemoryCache = _memoryCache;

            _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord);

            _activeMqDynamicHandler.CreateConsumer(responseQueueName, delegate (IMessage message)
            {
                try
                {
                    message.Acknowledge();
                    if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                    {
                        _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                        return;
                    }

                    nodeControlManager.IncreaseRequestCount(nodeRequestCounter, responseQueueName);
                    var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
                    if (asyncMessageHelper != null)
                    {
                        _memoryCache.Remove(message.NMSCorrelationID);
                        asyncMessageHelper.Message = message;
                        asyncMessageHelper.Trigger.Release();
                    }
                    else
                        _logger.LogInformation($"NoMessage Found with CId: {message.NMSCorrelationID} - Message: {message}");
                    nodeControlManager.DecreaseRequestCount(nodeRequestCounter, responseQueueName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Exception occured:");
                    throw;
                }
            });

            _activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
        }

        public void Release()
        {
            _activeMqDynamicHandler.ReleaseAmqObjects(new List<string> { nodeControlManager.GetNodeKey(), responseQueueName });
        }

        private T GetMemoryCache<T>(string key)
        {
            try
            {
                return _memoryCache.Get<T>(key);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
            }

            return default;
        }

    }
}
