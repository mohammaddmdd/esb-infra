using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionExceptioListeners;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners;
using ServiceBus.ApiGateway.BTM.Ard.Listeners.ArdListeners;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using System.Diagnostics;
using ServiceBus.ApiGateway.BTM.EndpointLogs.Listeners;
using ServiceBus.ApiGateway.Core.Business.Models;
using Spring.Messaging.Nms.Core;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.BTM.ReverseInProgress.Listeners;
using System.Collections.Concurrent;
using ServiceBus.QueueProvider.Observability;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.DynamicListeners;

namespace ServiceBus.ApiGateway.BTM
{
    public class InitiateActiveMq : IInitiateActiveMq
    {
        #region properties & constructors
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
        private readonly QueueConfiguration _queueOption;
        private readonly IMemoryCache _memoryCache;
        private readonly Options _options;

        private readonly TransactionListener _transactionListener;
        private readonly TransactionExListener _transactionExceptionListener;
        private readonly GeneralReverseListener _generalReverseListener;
        private readonly ReverseJobListener _reverseJobListener;
		private readonly ReverseInProgressListener _reverseInProgressListener;
        private readonly ArdListener _ardListener;
        private readonly ILogger<InitiateActiveMq> _logger;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly EndpointLogsListener _endpointLogsListener;
        private readonly IServiceProvider _serviceProvider;
        private readonly ISubNotificationContainer _container;
        private readonly NodeControlManager nodeControlManager;
        private string responseQueueName;
        ConcurrentStack<bool> nodeRequestCounterProxyQ = new ConcurrentStack<bool>();
        Dictionary<string, ConcurrentStack<bool>> nodeRequestCounterNotifs = new Dictionary<string, ConcurrentStack<bool>>();
        ConcurrentStack<bool> nodeRequestCounterReverseTransaction = new ConcurrentStack<bool>();

		public IReadOnlyCollection<string> ConsumerQueueNames => _activeMqDynamicHandler.MessageConsumers.Select(m => ((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)((Apache.NMS.ActiveMQ.MessageConsumer)m.Value).ConsumerInfo.Destination).QueueName).Distinct().ToList();

		public InitiateActiveMq(ILogger<InitiateActiveMq> logger, IActiveMqDynamicHandler activeMqDynamicHandler,
            QueueConfiguration QueueOption, IMemoryCache memoryCache, Options options, IWebHostEnvironment hostEnvironment,
            TransactionListener transactionListener, TransactionExListener transactionExceptionListener,
            GeneralReverseListener generalReverseListener, ReverseJobListener reverseJobListener,
			ArdListener ardListener, EndpointLogsListener endpointLogsListener, IServiceProvider serviceProvider,
			ISubNotificationContainer container, NodeControlManager nodeControlManager, ReverseInProgressListener reverseInProgressListener)
        {
            _logger = logger;
            _activeMqDynamicHandler = activeMqDynamicHandler;
            _queueOption = QueueOption;
            _options = options;
            _memoryCache = memoryCache;
            _activeMqDynamicHandler.MemoryCache = _memoryCache;
            _hostingEnvironment = hostEnvironment;
            _transactionListener = transactionListener;
            _transactionExceptionListener = transactionExceptionListener;
            _generalReverseListener = generalReverseListener;
            _reverseJobListener = reverseJobListener;
			_reverseInProgressListener = reverseInProgressListener;
            _ardListener = ardListener;
            _endpointLogsListener = endpointLogsListener;
            _serviceProvider = serviceProvider;
            _container = container;
            this.nodeControlManager = nodeControlManager;
            _reverseInProgressListener = reverseInProgressListener;

            if (_queueOption.EnableMultiWorkerProcess)
            {
                var nProcessID = Process.GetCurrentProcess().Id.ToString();
                responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;

            }
            else
                responseQueueName = Environment.MachineName + "/" + _hostingEnvironment.ApplicationName.Split('.').LastOrDefault();
        }
        #endregion

        public void Init()
        {
            _activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(_queueOption.SleepInBetweenRecoveryConnection);
            _activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromSeconds(_queueOption.MaxRecoveryTimeConnection);
            _activeMqDynamicHandler.MaxRetryOnExepion = _queueOption.MaxRetryOnExepion;
            //_activeMqDynamicHandler.WaitOnExceptionRecoveryTime = _queueOption.WaitOnExceptionRecoveryTime;
            _activeMqDynamicHandler.AckMode = (AcknowledgementMode)_queueOption.AcknowledgementMode;
            //todo=>  _activeMqDynamicHandler.RequestInsertWaitTime = TimeSpan.FromSeconds(_queueOption.InsertWaitTime);
            //_activeMqDynamicHandler.IsUseMemoryCache = _queueOption.IsUseMemoryCache;
            //_activeMqDynamicHandler.MemoryCache = _memoryCache;
            _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord);

            _options.DynamicTransactionQueuesAsync.Queues.ForEach( q=>
            {
                var qname = $"trx{q}";
                var exQ = $"trx{q}_Exception";
                CreateDynamicTransactionListener(qname, exQ);
                DynamicCreateTransactionExceptionQueue(exQ);
            });
            
            _options.DynamicTransactionQueuesSync.Queues.ForEach(q =>
            {
                var qname = $"trx{q}Sync";
                var exQ = $"trx{q}Sync_Exception";
                CreateDynamicTransactionListener(qname, exQ);
                DynamicCreateTransactionExceptionQueue(exQ);
            });

            // CreateTransactionQueue();
            CreateTransactionExceptionQueue();
            CreateTransactionExceptionPoolQueue();
            CreateReverseTransactionQueue();
            CreateReverseJobQueue();
            CreateNotificationQueue();
            CreateArdQueue();
            CreateProxyQueue();
            CreateEndPointLogsQueue();
            CreateReverseInProgressQueue();

            _activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
        }

		
		private void DynamicCreateTransactionExceptionQueue(string exQname)
        {
            var exTrxQName = QueueExecutorZoneManager.GetOrAdd(exQname).QueueName;

            nodeControlManager.RegisterCounter(RequestType.Queue, exTrxQName);

            var ackMode = (AcknowledgementMode)_options.Queues.TransactionExceptionInfo.AcknowledgementMode;
            _activeMqDynamicHandler.CreateSession(exTrxQName, ackMode);
            _activeMqDynamicHandler.CreateProducer(exTrxQName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);
            
            for (int i = 0; i < _options.Queues.TransactionExceptionInfo.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{exTrxQName}-{i}";

                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);

                _activeMqDynamicHandler.CreateConsumer(exTrxQName, delegate (IMessage message)
                {
                    using var _ = message.AddConsumeMessageToTrace();

					if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
					{
						message.Acknowledge();
						_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
						return;
					}

					if (nodeControlManager.IsProcessingLocked())
                        _logger.LogInformation($"BQ:{exTrxQName} - Locked  - coId: {message.NMSCorrelationID}");
                    else
                    {
                        nodeControlManager.IncreaseRequestCount(exTrxQName);
                        _transactionExceptionListener.ExQName = exTrxQName;
                        _transactionExceptionListener.OnMessage(message);
                    }
                }, nameWithIndex, true);
            }
        }

        private void CreateDynamicTransactionListener(string qname, string exQ)
        {

            var trxQName = QueueExecutorZoneManager.GetOrAdd(qname).QueueName;
            var trxExQName = QueueExecutorZoneManager.GetOrAdd(exQ).QueueName;
            nodeControlManager.RegisterCounter(RequestType.Queue, trxQName);

            var ackMode = (AcknowledgementMode)_options.Queues.TransactionInfo.AcknowledgementMode;
            _activeMqDynamicHandler.CreateSession(trxQName, ackMode);
            _activeMqDynamicHandler.CreateProducer(trxQName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);

            for (int i = 0; i < _options.Queues.TransactionInfo.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{trxQName}-{i}";

                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);
                _activeMqDynamicHandler.CreateConsumer(trxQName, delegate (IMessage message)
                {
                    using var _ = message.AddConsumeMessageToTrace();

					if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
					{
						message.Acknowledge();
						_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
						return;
					}

					if (nodeControlManager.IsProcessingLocked())
                        _logger.LogInformation($"Q:{trxQName} - Locked  - coId: {message.NMSCorrelationID}");
                    else
                    {
                        nodeControlManager.IncreaseRequestCount(trxQName);
                        _logger.LogInformation($"Q:{trxQName} - Message Recived - coId: {message.NMSCorrelationID}");
                        var scope = _serviceProvider.CreateScope();
                        var listener = scope.ServiceProvider.GetRequiredService<DynamicListener>();
                        listener.ExQName = trxExQName;
                        listener.OnMessage(message);
                        
                        _logger.LogInformation($"Q:{trxQName} - Message process finished - coId: {message.NMSCorrelationID}");
                    }
                }, nameWithIndex, true);

            }
        }

        private void CreateProxyQueue()
        {

            nodeControlManager.RegisterCounter(nodeRequestCounterProxyQ, RequestType.Queue, responseQueueName);

            for (int i = 0; i < _queueOption.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{responseQueueName}-{i}";
                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, (AcknowledgementMode)_queueOption.AcknowledgementMode, true);

                _activeMqDynamicHandler.CreateConsumer(responseQueueName, delegate (IMessage message)
                    {
                        try
                        {
							using var _ = message.AddConsumeMessageToTrace();

							message.Acknowledge();
                            if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                            {
                                _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                                return;
                            }
                            nodeControlManager.IncreaseRequestCount(nodeRequestCounterProxyQ, responseQueueName);

                            var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
                            _memoryCache.Remove(message.NMSCorrelationID);
                            if (asyncMessageHelper != null)//&& asyncMessageHelper.Message != null)
                            {
                                asyncMessageHelper.Message = message;
                                asyncMessageHelper.Trigger.Release();
                            }
                            nodeControlManager.DecreaseRequestCount(nodeRequestCounterProxyQ, responseQueueName);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Exception occured:");
                            throw;
                        }

                    }, nameWithIndex, true);
            }
        }

        #region private methods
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

            return default(T);
        }

        private void CreateArdQueue()
        {
            if (!_options.Queues.Ard.Enabled && !_options.Job.Ard.Enabled)
                return;

            var queueName = QueueExecutorZoneManager.Get(ActiveMqQueueName.Ard).QueueName;

            var ackMode = (AcknowledgementMode)_options.Queues.Ard.AcknowledgementMode;

            nodeControlManager.RegisterCounter(RequestType.Queue, queueName);

            if (_options.Job.Ard.Enabled)
            {
                _activeMqDynamicHandler.CreateSession(queueName, ackMode);
                _activeMqDynamicHandler.CreateProducer(queueName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);
            }

            if (_options.Queues.Ard.Enabled)
            {
                for (int i = 0; i < _options.Queues.Ard.ConcurrentConsumers; i++)
                {
                    var nameWithIndex = $"{queueName}-{i}";

                    _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);

                    _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);
					_activeMqDynamicHandler.CreateConsumer(queueName, delegate (IMessage message)
					{
						using var _ = message.AddConsumeMessageToTrace();

						if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
						{
                            message.Acknowledge();
							_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
							return;
						}

						if (nodeControlManager.IsProcessingLocked())
							_logger.LogInformation($"Ard - Locked  - coId: {message.NMSCorrelationID}");
						else
						{
							nodeControlManager.IncreaseRequestCount(queueName);
							_ardListener.OnMessage(message);
						}
					}, nameWithIndex, true);
                }
            }
        }

		private void CreateNotificationQueue()
        {
            if (!_options.Queues.Notifications.Enabled && !_options.Job.Notification.Enabled)
                return;

            var ackMode = (AcknowledgementMode)_options.Queues.Notifications.AcknowledgementMode;

            foreach (KeyValuePair<ActiveMqQueueName, Type> item in _container.SubTypeNotifications)
            {
                var queueName = QueueExecutorZoneManager.Get(item.Key).QueueName;

                if (_options.Job.Notification.Enabled)
                {
                    _activeMqDynamicHandler.CreateSession(queueName, ackMode);
                    _activeMqDynamicHandler.CreateProducer(queueName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);
                }

                if (_options.Queues.Notifications.Enabled)
                {
                    var listener = (IMessageListener)_serviceProvider.GetService(item.Value);

                    nodeRequestCounterNotifs.Add(queueName, new ConcurrentStack<bool>());
                    nodeControlManager.RegisterCounter(nodeRequestCounterNotifs[queueName], RequestType.Queue, queueName);

                    for (int i = 0; i < _options.Queues.Notifications.ConcurrentConsumers; i++)
                    {
                        var nameWithIndex = $"{item.Key}-{i}";

                        _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                        _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);
                        _activeMqDynamicHandler.CreateConsumer(queueName, delegate (IMessage message)
                        {
							using var _ = message.AddConsumeMessageToTrace();

							if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
							{
								message.Acknowledge();
								_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
								return;
							}

							if (nodeControlManager.IsProcessingLocked())
                                _logger.LogInformation($"{item.Key} - Locked  - coId: {message.NMSCorrelationID}");
                            else
                            {
                                var qName = QueueExecutorZoneManager.Get(item.Key).QueueName;
                                nodeControlManager.IncreaseRequestCount(nodeRequestCounterNotifs[qName], qName);

								listener.OnMessage(message);
                                //nodeControlManager.DecreaseRequestCount(nodeRequestCounterNotifs[qName], qName);
                            }
                        }, nameWithIndex, true);
                    }
                }
            }

        }

        private void CreateReverseJobQueue()
        {
            if (!_options.Queues.ReverseJobs.Enabled && !_options.Job.ReverseJobInfo.Enabled)
                return;

            var queueName = QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseJobs).QueueName;

            nodeControlManager.RegisterCounter(RequestType.Queue, queueName);

            var ackMode = (AcknowledgementMode)_options.Queues.ReverseJobs.AcknowledgementMode;

            if (_options.Job.ReverseJobInfo.Enabled)
            {
                _activeMqDynamicHandler.CreateSession(queueName, ackMode);
                _activeMqDynamicHandler.CreateProducer(queueName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);
            }

            if (_options.Queues.ReverseJobs.Enabled)
            {
                for (int i = 0; i < _options.Queues.ReverseJobs.ConcurrentConsumers; i++)
                {
                    var nameWithIndex = $"{queueName}-{i}";

                    _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);

                    _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);
                    _activeMqDynamicHandler.CreateConsumer(queueName, delegate (IMessage message)
                    {
						using var _ = message.AddConsumeMessageToTrace();

						if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
						{
							message.Acknowledge();
							_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
							return;
						}

						if (nodeControlManager.IsProcessingLocked())
                            _logger.LogInformation($"ReverseJobs - Locked  - coId: {message.NMSCorrelationID}");
                        else
                        {
                            nodeControlManager.IncreaseRequestCount(queueName);
                            _reverseJobListener.OnMessage(message);
                        }
                    }, nameWithIndex, true);
                }
            }
        }

		//private void CreateTransactionQueue()
		//{
		//	if (!_options.Queues.TransactionInfo.Enabled)
		//		return;

		//	var trxQName = QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions).QueueName;
		//	nodeControlManager.RegisterCounter(RequestType.Queue, trxQName);

		//	var syncTrxQName = QueueExecutorZoneManager.Get(ActiveMqQueueName.TransactionsSync).QueueName;
		//	nodeControlManager.RegisterCounter(RequestType.Queue, syncTrxQName);

		//	var ackMode = (AcknowledgementMode)_options.Queues.TransactionInfo.AcknowledgementMode;
		//	_activeMqDynamicHandler.CreateSession(trxQName, ackMode);
		//	_activeMqDynamicHandler.CreateProducer(trxQName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);

		//	_activeMqDynamicHandler.CreateSession(syncTrxQName, ackMode);
		//	_activeMqDynamicHandler.CreateProducer(syncTrxQName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);


		//	for (int i = 0; i < _options.Queues.TransactionInfo.ConcurrentConsumers; i++)
		//	{
		//		var nameWithIndex = $"{trxQName}-{i}";
		//		var nameWithIndexSync = $"{syncTrxQName}-{i}";

		//		_activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
		//		_activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);
		//		_activeMqDynamicHandler.CreateConsumer(trxQName, delegate (IMessage message)
		//		{
		//			using var _ = message.AddConsumeMessageToTrace();

		//			if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
		//			{
		//				message.Acknowledge();
		//				_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
		//				return;
		//			}

		//			if (nodeControlManager.IsProcessingLocked())
		//				_logger.LogInformation($"AsyncTransaction - Locked  - coId: {message.NMSCorrelationID}");
		//			else
		//			{
		//				nodeControlManager.IncreaseRequestCount(trxQName);
		//				_logger.LogInformation($"AsyncTransaction - Message Recived - coId: {message.NMSCorrelationID}");
		//				_transactionListener.OnMessage(message);
		//				_logger.LogInformation($"AsyncTransaction - Message process finished - coId: {message.NMSCorrelationID}");
		//			}
		//		}, nameWithIndex, true);


		//		_activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndexSync);
		//		_activeMqDynamicHandler.CreateSession(nameWithIndexSync, ackMode, true);
		//		_activeMqDynamicHandler.CreateConsumer(syncTrxQName, delegate (IMessage message)
		//		{
		//			using var _ = message.AddConsumeMessageToTrace();

		//			if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
		//			{
		//				message.Acknowledge();
		//				_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
		//				return;
		//			}

		//			if (nodeControlManager.IsProcessingLocked())
		//				_logger.LogInformation($"SyncTransaction - Locked  - coId: {message.NMSCorrelationID}");
		//			else
		//			{
		//				nodeControlManager.IncreaseRequestCount(syncTrxQName);
		//				_logger.LogInformation($"SyncTransaction - Message Recived - coId: {message.NMSCorrelationID}");
		//				_transactionListener.OnMessage(message);
		//				_logger.LogInformation($"SyncTransaction - Message process finished - coId: {message.NMSCorrelationID}");
		//			}
		//		}, nameWithIndexSync, true);
		//	}
		//}

		private void CreateTransactionExceptionQueue()
        {
            if (!_options.Queues.TransactionExceptionInfo.Enabled)
                return;

            var syncTrxQName = QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmException).QueueName;

            nodeControlManager.RegisterCounter(RequestType.Queue, syncTrxQName);

            var ackMode = (AcknowledgementMode)_options.Queues.TransactionExceptionInfo.AcknowledgementMode;
            _activeMqDynamicHandler.CreateSession(syncTrxQName, ackMode);
            _activeMqDynamicHandler.CreateProducer(syncTrxQName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);

            for (int i = 0; i < _options.Queues.TransactionExceptionInfo.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{syncTrxQName}-{i}";

                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);

                _activeMqDynamicHandler.CreateConsumer(syncTrxQName, delegate (IMessage message)
                    {
						using var _ = message.AddConsumeMessageToTrace();

						if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
						{
							message.Acknowledge();
							_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
							return;
						}

						if (nodeControlManager.IsProcessingLocked())
                            _logger.LogInformation($"BtmException - Locked  - coId: {message.NMSCorrelationID}");
                        else
                        {
                            nodeControlManager.IncreaseRequestCount(syncTrxQName);
                            _transactionExceptionListener.OnMessage(message);
                        }
                    }, nameWithIndex, true);
            }
        }

        private void CreateTransactionExceptionPoolQueue()
        {
            var ackMode = (AcknowledgementMode)_options.Queues.TransactionExceptionInfo.AcknowledgementMode;
            _activeMqDynamicHandler.CreateSession(QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmExceptionPool).QueueName, ackMode);
            _activeMqDynamicHandler.CreateProducer(QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmExceptionPool).QueueName, MsgDeliveryMode.NonPersistent);
        }

        private void CreateReverseTransactionQueue()
        {
            if (!_options.Queues.ReverseTransaction.Enabled)
                return;

            var qName = QueueExecutorZoneManager.Get(ActiveMqQueueName.Reversetransactions).QueueName;

            nodeControlManager.RegisterCounter(nodeRequestCounterReverseTransaction, RequestType.Queue, qName);

            var ackMode = (AcknowledgementMode)_options.Queues.ReverseTransaction.AcknowledgementMode;

            _activeMqDynamicHandler.CreateSession(qName, ackMode);
            _activeMqDynamicHandler.CreateProducer(qName, MsgDeliveryMode.NonPersistent, _queueOption.EnableProducerHealthCheck);

            for (int i = 0; i < _options.Queues.ReverseTransaction.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{qName}-{i}";

                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);
                _activeMqDynamicHandler.CreateConsumer(qName, delegate (IMessage message)
                    {
						using var _ = message.AddConsumeMessageToTrace();

						if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
						{
							message.Acknowledge();
							_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
							return;
						}

						if (nodeControlManager.IsProcessingLocked())
                            _logger.LogInformation($"ReverseTransactions - Locked  - coId: {message.NMSCorrelationID}");
                        else
                        {
                            nodeControlManager.IncreaseRequestCount(nodeRequestCounterReverseTransaction, qName);
                            _generalReverseListener.OnMessage(message);
                            //nodeControlManager.DecreaseRequestCount(nodeRequestCounterReverseTransaction, qName);
                        }
                    }, nameWithIndex, true);
            }
        }

        private void CreateEndPointLogsQueue()
        {
            if (_options.Queues.EndpointLogs.Enabled)
            {
                var qName = QueueExecutorZoneManager.Get(ActiveMqQueueName.EndpointLogs).QueueName;
                var ackMode = (AcknowledgementMode)_options.Queues.EndpointLogs.AcknowledgementMode;

                for (int i = 0; i < _options.Queues.EndpointLogs.ConcurrentConsumers; i++)
                {
                    var nameWithIndex = $"{qName}-{i}";

                    _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                    _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);

                    var consumer = _activeMqDynamicHandler.CreateConsumer(_options.Queues.EndpointLogs.ListenQueueName, nameWithIndex, enableDistributionConsumers: true);
                    _endpointLogsListener.Init(consumer);
                }
            }
        }

        private void CreateReverseInProgressQueue()
        {
            if (!_options.Queues.ReverseInProgress.Enabled)
                return;

            var qName = QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseInProgress).QueueName;

            nodeControlManager.RegisterCounter(RequestType.Queue, qName);

            var ackMode = (AcknowledgementMode)_options.Queues.ReverseInProgress.AcknowledgementMode;

            for (int i = 0; i < _options.Queues.ReverseInProgress.ConcurrentConsumers; i++)
            {
                var nameWithIndex = $"{qName}-{i}";

                _activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord, true, nameWithIndex);
                _activeMqDynamicHandler.CreateSession(nameWithIndex, ackMode, true);

                _activeMqDynamicHandler.CreateConsumer(qName, delegate (IMessage message)
                {
                    using var _ = message.AddConsumeMessageToTrace();

					if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
					{
						message.Acknowledge();
						_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
						return;
					}

					if (nodeControlManager.IsProcessingLocked())
                        _logger.LogInformation($"ReverseInProgress - Locked  - coId: {message.NMSCorrelationID}");
                    else
                    {
                        nodeControlManager.IncreaseRequestCount(qName);
                        _reverseInProgressListener.OnMessage(message);
                    }
                }, nameWithIndex, true);
            }
        }

		#endregion

		public void Release()
        {
            _activeMqDynamicHandler.ReleaseAmqObjects(new List<string> { nodeControlManager.GetNodeKey(), responseQueueName });
        }
    }
}
