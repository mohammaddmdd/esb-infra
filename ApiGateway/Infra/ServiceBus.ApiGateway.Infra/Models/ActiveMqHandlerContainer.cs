using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Models
{
    public class DlqHandler
    {
        public string Uri { get; private set; }
        public bool IsReadyToRemove { get; private set; } = false;
        public IncomingQueueHandler Handler { get; private set; }
        public List<string> queueIds = new List<string>();
        public bool isConfigDlq = false;

        public DlqHandler(string uri, string queueId, IncomingQueueHandler handler, bool isConfigDlq)
        {
            this.Uri = uri;
            this.Handler = handler;
            queueIds.Add(queueId);
            this.isConfigDlq = isConfigDlq;
        }

        public void Add(string queueId)
        {
            if (!queueIds.Contains(queueId))
                queueIds.Add(queueId);
        }

        public void Disable(string queueId)
        {
            if (isConfigDlq)
                return;

            if (queueIds.Contains(queueId))
                queueIds.Remove(queueId);

            if (queueIds.Count == 0)
            {
                Handler.Disable();
                IsReadyToRemove = true;
            }
        }

    }
    public class DlqContainer
    {
        private ConcurrentDictionary<string, DlqHandler> dlqHandlers { get; set; }
            = new ConcurrentDictionary<string, DlqHandler>();

        public bool IsCreatedBefore(string uri)
        {
            if (dlqHandlers.ContainsKey(uri))
                return true;

            return false;
        }

        public IncomingQueueHandler Get(string uri)
        {
            if (IsCreatedBefore(uri))
                return dlqHandlers[uri].Handler;

            return null;
        }
        public void Add(string uri, string queueId, IncomingQueueHandler handler = null)
        {
            if (!dlqHandlers.ContainsKey(uri))
                dlqHandlers.TryAdd(uri, new DlqHandler(uri, queueId, handler, false));

            var dlqHandler = dlqHandlers[uri];
            dlqHandler.Add(queueId);
        }

        public void AddAsConfigBase(string uri, string queueId, IncomingQueueHandler handler)
        {
            if (!dlqHandlers.ContainsKey(uri))
            {
                dlqHandlers.TryAdd(uri, new DlqHandler(uri, queueId, handler, true));
                return;
            }

            var dlqHandler = dlqHandlers[uri];
            dlqHandler.isConfigDlq = true;
        }

        public void Disable(string queueId)
        {
            var dlqs = dlqHandlers.Values.Where(a => a.queueIds.Contains(queueId)).ToList();
            foreach (var dlq in dlqs)
            {
                dlq.Disable(queueId);
                if (dlq.IsReadyToRemove)
                    dlqHandlers.Remove(dlq.Uri, out _);
            }
        }
    }

    public class IncomingQueueHandlerWrapper
    {
        private readonly DlqContainer dlqContainer;
        public string QueueId { get; private set; }
        public bool IsConfigBase { get; private set; }
        public IncomingQueueHandler ProducerConsumerHandler { get; private set; }
        public Dictionary<string, IncomingQueueHandler> DlqHandlers { get; private set; } = new Dictionary<string, IncomingQueueHandler>();

        public IncomingQueueHandlerWrapper(string queueId, DlqContainer dlqContainer, IncomingQueueHandler producerConsumerHandler = null)
        {
            QueueId = queueId;
            ProducerConsumerHandler = producerConsumerHandler;
            this.dlqContainer = dlqContainer;

        }

        public void AddDlqHandler(string uri, IncomingQueueHandler dlqHandler, bool isConfigBase)
        {
            IsConfigBase = isConfigBase;

            if (isConfigBase)
                dlqContainer.AddAsConfigBase(uri, QueueId, dlqHandler);
            else
                dlqContainer.Add(uri, QueueId, dlqHandler);

            if (!DlqHandlers.ContainsKey(uri))
                DlqHandlers.Add(uri, dlqHandler);

        }

        public void Disable()
        {
            ProducerConsumerHandler?.Disable();
            dlqContainer.Disable(this.QueueId);
        }
    }
    public class ActiveMqHandlerContainer : IActiveMqHandlerContainer
    {
        #region properties & constructors
        private readonly ILoggerFactory _loggerFactory;
        private readonly ILogger<ActiveMqHandlerContainer> _logger;
        private readonly QueueConfiguration _queueConfig;
        private readonly IMemoryCache _memoryCache;
        private readonly IAppBuilder _appBuilder;
        private readonly QueueRequestOption _queueRequestOption;
        private readonly NodeControlManager nodeControlManager;
		private DlqContainer _dlqContainer = new DlqContainer();
        public ConcurrentDictionary<string, IncomingQueueHandlerWrapper> IncomingQueueHandlers { get; set; }
            = new ConcurrentDictionary<string, IncomingQueueHandlerWrapper>();
        private readonly IInfraCacheService _backendCacheService;

        public ActiveMqHandlerContainer(ILoggerFactory loggerFactory, QueueConfiguration queueConfig, IMemoryCache memoryCache,
            IAppBuilder appBuilder, QueueRequestOption queueRequestOption,
            NodeControlManager nodeControlManager, IInfraCacheService backendCacheService)
        {
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.CreateLogger<ActiveMqHandlerContainer>();
            _queueConfig = queueConfig;
            _memoryCache = memoryCache;
            _appBuilder = appBuilder;
            _queueRequestOption = queueRequestOption;
            this.nodeControlManager = nodeControlManager;
            _backendCacheService = backendCacheService;
        }

        #endregion

        public void AddConfigBaseDlq()
        {
            var uris = ExtractUri(_queueConfig.ConnectionUri);
            for (int i = 0; i < uris.Count; i++)
                CreateConfigBaseDlqConcumer(Constants.DLQ_QueueName, uris[i], _queueConfig.QueuePassWord, _queueConfig.QueueUserName,
                        (AcknowledgementMode)_queueConfig.AcknowledgementMode, $"{Constants.DLQ_QueueId}_{i}", "");
        }

        public (Guid, bool) AddQueue(AMQueue aMQueue)
        {
            (Guid, bool) res = (Guid.Empty, false);
            _logger.LogDebug($"TryToAddQ. InQName: {aMQueue.InBondQueueName}, OutQName: {aMQueue.OutBondQueueName}");
            try
            {
                if (!aMQueue.Enabled)
                    res = (aMQueue.Id, true);
                else if (!AddProducer(aMQueue))
                    res = (aMQueue.Id, false);
                else if (!AddConsumer(aMQueue))
                    res = (aMQueue.Id, false);
                else if (aMQueue.EnableDlqConsumer)
                {
                    AddDlqConsumer(aMQueue);
                    res = (aMQueue.Id, true);
                }
                else
                    res = (aMQueue.Id, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            //if (!aMQueue.Enabled)
            //    return (aMQueue.Id, true);

            //if (!AddProducer(aMQueue))
            //    return (aMQueue.Id, false);

            //if (!AddConsumer(aMQueue))
            //    return (aMQueue.Id, false);

            //if (aMQueue.EnableDlqConsumer)
            //    AddDlqConsumer(aMQueue);

            //return (aMQueue.Id, true);
            _logger.LogDebug($"FinishAddQ. InQName: {aMQueue.InBondQueueName}, OutQName: {aMQueue.OutBondQueueName}");

            return res;
        }

        //public void DisableHandler(string queueId)
        //{
        //    _logger.LogDebug($"StartDisableHandler: {queueId}");

        //    var handler = IncomingQueueHandlers[queueId];
        //    handler.Disable();
        //    IncomingQueueHandlers.Remove(queueId, out var _);

        //    _logger.LogDebug($"DisableHandler: {queueId} Finished.");
        //}

        public void Delete(List<string> deletedIds)
        {
            _logger.LogDebug("Try to delete Q");

            foreach (var id in deletedIds)
            {
                var handler = IncomingQueueHandlers[id];
                _logger.LogDebug($"ConsumerQueueName: {handler.ProducerConsumerHandler.ConsumerQueueName}, ProducerQueueName: {handler.ProducerConsumerHandler.ProducerQueueNameOrPrefix}.");

                handler.Disable();
                IncomingQueueHandlers.Remove(id, out var _);
            }

            _logger.LogDebug($"delete Q finished.");
        }

        #region private methods
        private bool AddConsumer(AMQueue aMQueue)
        {
            _logger.LogDebug($"StartAddConsumer: {aMQueue.InBondQueueName}");

            var handler = AddOrGetProducerConsumerHandler(aMQueue.Id.ToString(), aMQueue.CorrellationName);
            var created = handler.CreateConsumer(CreateActiveDynamicHandlerObject(), aMQueue.InEndPointAddress, aMQueue.InPassword, aMQueue.InUserName, aMQueue.InBondQueueName, aMQueue.AcknowledgementMode, aMQueue.MaxIncomingRequestCount, aMQueue.MaxIncomingRequestCheckingInterval, aMQueue.IsBatch, aMQueue.MaxCount, aMQueue.MaxTime, aMQueue.AcknowledgementStrategy, aMQueue.ConcurrentConsumerCount, aMQueue.Id.ToString(),
                aMQueue.EnableCheckingDuplicateMsg, aMQueue.DuplicateMsgCheckingInterval);

            _logger.LogDebug($"AddConsumer: {aMQueue.InBondQueueName} Finished. IsCreated: {created}");
            return created;
        }

        private bool AddProducer(AMQueue aMQueue)
        {
            _logger.LogDebug($"StartAddProducer: {aMQueue.OutBondQueueName}");

            var handler = AddOrGetProducerConsumerHandler(aMQueue.Id.ToString(), aMQueue.CorrellationName);
            var created = handler.CreateProducer(CreateActiveDynamicHandlerObject(), aMQueue.OutEndPointAddress, aMQueue.OutUserName, aMQueue.OutPassword, aMQueue.OutBondQueueName, aMQueue.AcknowledgementMode, aMQueue.MsgDeliveryMode);

            _logger.LogDebug($"AddProducer: {aMQueue.OutBondQueueName} Finished. IsCreated: {created}");
            return created;

        }

        private void CreateConfigBaseDlqConcumer(string queueName, string endPointAddress, string password, string userName,
            AcknowledgementMode ackmode, string id, string correllationName = null)
        {
            _logger.LogDebug($"Try to create configDlqConsumer: {queueName}.");

            var handler = IncomingQueueHandler.CreateObject(id, _appBuilder.RequestDelegate,
                    _loggerFactory.CreateLogger<IncomingQueueHandler>(), correllationName, _queueRequestOption, nodeControlManager, _backendCacheService);
            var created = handler.CreateDLQConsumer(CreateActiveDynamicHandlerObject(), endPointAddress, password, userName, Constants.DLQ, ackmode);

            var agregator = new IncomingQueueHandlerWrapper(id, _dlqContainer);
            agregator.AddDlqHandler(endPointAddress, handler, true);

            IncomingQueueHandlers.TryAdd(endPointAddress, agregator);


            _logger.LogDebug($"Add ConfigDlqConsumer: {id} Finished. IsCreated: {created}");
        }

        private void AddDlqConsumer(AMQueue aMQueue)
        {
            _logger.LogDebug($"StartAddDlqConsumer.");

            try
            {
                var uris = ExtractUri(aMQueue.InEndPointAddress);
                for (int i = 0; i < uris.Count; i++)
                    CreateDlqConcumer(aMQueue.InBondQueueName, uris[i], aMQueue.InPassword, aMQueue.InUserName,
                        (AcknowledgementMode)aMQueue.AcknowledgementMode, aMQueue.Id.ToString(), aMQueue.CorrellationName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddDlqConsumerExc");
            }
        }

        private IncomingQueueHandler AddOrGetProducerConsumerHandler(string queueId, string correllationName)
        {
            if (IncomingQueueHandlers.ContainsKey(queueId))
                return IncomingQueueHandlers[queueId].ProducerConsumerHandler;

            var handler = IncomingQueueHandler.CreateObject(queueId, _appBuilder.RequestDelegate,
                _loggerFactory.CreateLogger<IncomingQueueHandler>(), correllationName, _queueRequestOption, nodeControlManager, _backendCacheService);

            IncomingQueueHandlers.TryAdd(queueId, new IncomingQueueHandlerWrapper(queueId, _dlqContainer, handler));
            return handler;
        }

        private void CreateDlqConcumer(string queueName, string endPointAddress, string password, string userName,
            AcknowledgementMode ackmode, string id, string correllationName = null)
        {
            _logger.LogDebug($"Try to create DlqConsumer: {queueName}.");

            if (_dlqContainer.IsCreatedBefore(endPointAddress))
            {
                _dlqContainer.Add(endPointAddress, id);
                var handler = _dlqContainer.Get(endPointAddress);
                IncomingQueueHandlers[id].AddDlqHandler(endPointAddress, handler, false);
                return;
            }


            var newHandler = IncomingQueueHandler.CreateObject(id, _appBuilder.RequestDelegate,
                    _loggerFactory.CreateLogger<IncomingQueueHandler>(), correllationName, _queueRequestOption, nodeControlManager, _backendCacheService);
            var created = newHandler.CreateDLQConsumer(CreateActiveDynamicHandlerObject(), endPointAddress, password, userName, Constants.DLQ, ackmode);

            if (created)
                IncomingQueueHandlers[id].AddDlqHandler(endPointAddress, newHandler, false);

            _logger.LogDebug($"AddDlqConsumer: {queueName} Finished. IsCreated: {created}");
        }


        private IActiveMqDynamicHandler CreateActiveDynamicHandlerObject()
        {
            return new ActiveMqDynamicHandler(_loggerFactory.CreateLogger<ActiveMqDynamicHandler>(), _queueConfig)
            {
                RecoveryInterval = TimeSpan.FromMilliseconds(_queueConfig.SleepInBetweenRecoveryConnection),
                MaxRecoveryTime = TimeSpan.FromMilliseconds(_queueConfig.MaxRecoveryTimeConnection),
                MaxRetryOnExepion = _queueConfig.MaxRetryOnExepion,
                AckMode = (AcknowledgementMode)_queueConfig.AcknowledgementMode,
                MemoryCache = _memoryCache
            };
        }


        private List<string> ExtractUri(string path)
        {
            var splitedPath = path.SplitString("?")[0];
            if (!splitedPath.StartsWith("failover"))
                return new List<string> { splitedPath };

            splitedPath = splitedPath.Replace("failover:(", "").Replace(")", "");
            var extractedUris = new List<string>();
            foreach (var item in splitedPath.SplitString(","))
                extractedUris.Add(item);

            return extractedUris;
        }


        #endregion
    }
}
