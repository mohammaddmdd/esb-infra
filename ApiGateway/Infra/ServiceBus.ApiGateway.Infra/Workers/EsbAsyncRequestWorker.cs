using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using Spring.Messaging.Nms.Core;
using System;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Workers
{
    public class EsbAsyncRequestWorker : IRequestWorker
    {
        private readonly ILogger<EsbAsyncRequestWorker> _logger;
        private readonly IActiveMqListenToQueue _listenToQueue;
        private readonly QueueConfiguration _option;
        private readonly IMessageListener _messageListener;
        private readonly IServiceProvider _serviceProvider;
        private readonly NodeControlManager nodeControlManager;
        private ContainerMessageListener containerMessageListener;

        public EsbAsyncRequestWorker(
            ILogger<EsbAsyncRequestWorker> logger,
            QueueConfiguration option,
            IActiveMqListenToQueue listenToQueue,
            IMessageListener messageListener,
            IServiceProvider serviceProvider,
            NodeControlManager nodeControlManager)
        {
            _logger = logger;
            _option = option;
            _listenToQueue = listenToQueue;
            _messageListener = messageListener;
            this._serviceProvider = serviceProvider;
            this.nodeControlManager = nodeControlManager;
        }

        public async Task ExecuteAsync()
        {
            _logger.LogDebug("Start Worker EsbAsyncRequest Queue Listener");
            try
            {
                var queueName = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
                queueName = queueName.Insert(queueName.IndexOf('?'), $"/{Environment.MachineName}");
                var reqContent = new RestoreAsyncRequestMdoel()
                {
                    AsyncQAddress = queueName,
                    ClientId = "1",
                    RequestId = "IntiateEsb",
                    UptimeDate = DateTime.Now
                }.ToJson();
                var request = new DispatcherMessageHttpReq
                {
                    RequestId = "IntiateEsb",
                    RequestTimeout = TimeSpan.FromMilliseconds(SystemSettings.DispatcherOptions.BtmTimeout),
                    BodyBytes = Encoding.UTF8.GetBytes(reqContent),
                    HttpMethod = HttpMethodType.Post,
                    RequestZone = QueueExecutorZoneManager.Deserialize(SystemSettings.RequestManagerOptions.BtmZone),
                    ContentType = "application/json",
                    EndPointModel = new EndPointModel { EndPointUri = SystemSettings.RequestManagerOptions.BtsUrl + "AsyncRequest/RestoreInprogressAsyncs" },
                    ESBConnectionType = ESBConnectionType.PassThrough,
                };
                var qModel = CreateBtsActiveMqMessageModel("IntiateEsb", "1", request.RequestZone, request.ToJson(true), request.RequestTimeout);

                containerMessageListener = await _listenToQueue.CreateListener(CreateActiveMqListener());
                using (var scope = _serviceProvider.CreateScope())
                {
                    var requestManager = scope.ServiceProvider.GetService<IRequestManager>();
                    var responseMessage = await requestManager.SendingHttpRequestToProxySync(qModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"EsbAsyncRequestWorker Error {ex.Message}");
            }
        }

        public void ReleaseConsumer()
        {
            containerMessageListener.Shutdown();
        }

        private IActiveMqListener CreateActiveMqListener()
        {
            var queueName = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
            queueName = queueName.Insert(queueName.IndexOf('?'), $"/{Environment.MachineName}");
            nodeControlManager.RegisterCounter(RequestType.Queue, queueName);
            return new ActiveMqListener
            {
                Destination = queueName,
                ConcurrentConsumers = SystemSettings.RequestManagerOptions.AsyncRequestConcurrentConsumers,
                MessageListener = _messageListener,
                AcknowledgementMode = SystemSettings.RequestManagerOptions.AsyncRequestAcknowledgementMode,
                ConnectionUri = _option.ConnectionUri,
                QueuePassWord = _option.QueuePassWord,
                QueueUserName = _option.QueueUserName
            };
        }

        private IQueueSendProxyMessage CreateBtsActiveMqMessageModel(string requestId, string clientId, QueueExecutorZone queueName, string model, TimeSpan timeout)
        {
            var message = new ActiveMqProxyMessage
            {
                MessageBody = model,
                DataKind = (int)ProxyReqKind.HttpRequest,
                DataKindName = ProxyReqKind.HttpRequest.ToString(),
                RequestId = requestId
            };
            return ActiveMqSendProxyMessage.Create(message, queueName, timeout, timeout.Add(TimeSpan.FromMilliseconds(SystemSettings.QueueConfiguration.SenderCareTime)));

        }
        private class RestoreAsyncRequestMdoel
        {
            public string RequestId { get; set; }
            public string ClientId { get; set; }
            public string AsyncQAddress { get; set; }
            public DateTime UptimeDate { get; set; }


        }


    }
}
