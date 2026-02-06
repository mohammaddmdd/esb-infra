using Apache.NMS;
using Apache.NMS.Policies;
using Apache.NMS.Util;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.QueueProvider.Exceptions;
using ServiceBus.QueueProvider.Interfaces;
using Spring.Messaging.Nms.Connections;
using Spring.Messaging.Nms.Core;
using Spring.Messaging.Nms.Support;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace ServiceBus.QueueProvider.Models
{
    public class ActiveMqInternalCommon : NmsAccessor, IActiveMqInternalCommon
    {
        public ActiveMqInternalCommon(ILogger<ActiveMqInternalCommon> _logger)
        {
            logger = _logger;
            ResponseBuffer = new ConcurrentDictionary<string, IAsyncMessageHelper>();
        }
        #region Fields
        public ILogger<ActiveMqInternalCommon> logger;
        private string clientId;
        private IExceptionListener exceptionListener;
        private bool autoStartup = true;
        private IConnection sharedConnection;
        private bool sharedConnectionStarted = false;
        protected object sharedConnectionMonitor = new object();
        protected object objectMonitor = new object();
        private volatile bool active = false;
        private bool running = false;
        protected object lifecycleMonitor = new object();
        public static string DEFAULT_RECOVERY_INTERVAL = "1s";
        public static string DEFAULT_MAX_RECOVERY_TIME = "1m";
        private TimeSpan recoveryInterval = new TimeSpan(0, 0, 0, 1, 0);
        private TimeSpan maxRecoveryTime = new TimeSpan(0, 0, 1, 0, 0);
        private int waitOnExceptionRecoveryTime = 1;
        private AcknowledgementMode ackMode;
        private TimeSpan requestInsertWaitTime;
        private bool isUseMemoryCache;
        private IMemoryCache memoryCache;

        private IMessageProducer _producerDmz;
        private IMessageProducer _producerTransactions;
        private IMessageProducer _producerReverseTransactions;
        private IMessageProducer _producerMz;
        private IMessageProducer _producerReply;
        private IMessageProducer _producerProxyException;
        private IMessageProducer _producerBtmException;
        private IMessageProducer _producerBtmExceptionPool;
        private IMessageProducer _producerEsbAsyncRequest;
        private IMessageProducer _producerEndpointLogs;
        private IMessageConsumer _responseConsumer;
        private ISession _sessionTransactions;
        private ISession _sessionReverseTransactions;
        private ISession _sessionDmz;
        private ISession _sessionMz;
        private ISession _sessionReply;

        private ISession _sessionNotification;
        private ISession _sessionNotificationException;
        private ISession _sessionNotificationExceptionPool;

        private ISession _sessionArd;
        private ISession _sessionArdException;
        private ISession _sessionArdExceptionPool;

        private ISession _sessionReverseJob;
        private ISession _sessionReverseJobException;
        private ISession _sessionReverseJobExceptionPool;


        private IMessageProducer _producerNotification;
        private IMessageProducer _producerNotificationException;
        private IMessageProducer _producerNotificationExceptionPool;

        private IMessageProducer _producerArd;
        private IMessageProducer _producerArdException;
        private IMessageProducer _producerArdExceptionPool;

        private IMessageProducer _producerReverseJob;
        private IMessageProducer _producerReverseJobException;
        private IMessageProducer _producerReverseJobExceptionPool;

        private ISession _sessionConsumer;
        private ISession _sessionProxyException;
        private ISession _sessionBtmException;
        private ISession _sessionBtmExceptionPool;
        private ISession _sessionEsbAsyncRequest;
        private ISession _sessionEndpointLogs;
        private ITemporaryQueue _tempQueue;
        private DateTime? createCon;
        private DateTime? createTransactionCon;

        private ConcurrentDictionary<string, (IMessageProducer, ISession)> _messageProducers;
        #endregion

        #region Properties       
        public IMessageProducer ProducerDmz { get { return _producerDmz; } }

        public IMessageProducer ProducerTransactions { get { return _producerTransactions; } }
        public IMessageProducer ProducerReverseTransactions { get { return _producerReverseTransactions; } }

        public IMessageProducer ProducerNotification { get { return _producerNotification; } }
        public IMessageProducer ProducerNotificationException { get { return _producerNotificationException; } }
        public IMessageProducer ProducerNotificationExceptionPool { get { return _producerNotificationExceptionPool; } }


        public IMessageProducer ProducerArd { get { return _producerArd; } }
        public IMessageProducer ProducerArdException { get { return _producerArdException; } }
        public IMessageProducer ProducerArdExceptionPool { get { return _producerArdExceptionPool; } }

        public IMessageProducer ProducerReverseJob { get { return _producerReverseJob; } }
        public IMessageProducer ProducerReverseJobException { get { return _producerReverseJobException; } }
        public IMessageProducer ProducerReverseJobExceptionPool { get { return _producerReverseJobExceptionPool; } }


        public IMessageProducer ProducerMz { get { return _producerMz; } }

        public IMessageProducer ProducerReply { get { return _producerReply; } }

        public IMessageProducer ProducerProxyException { get { return _producerProxyException; } }

        public IMessageProducer ProducerBtmException { get { return _producerBtmException; } }

        public IMessageProducer ProducerBtmExceptionPool { get { return _producerBtmExceptionPool; } }

        public IMessageProducer ProducerEsbAsyncRequest { get { return _producerEsbAsyncRequest; } }

        public IMessageProducer ProducerEndpointLogs { get { return _producerEndpointLogs; } }


        public IMessageConsumer ResponseConsumer { get { return _responseConsumer; } }

        public ITemporaryQueue TempQueue { get { return _tempQueue; } }

        public ISession SessionTransactions { get { return _sessionTransactions; } }
        public ISession SessionReverseTransactions { get { return _sessionReverseTransactions; } }

        public ISession SessionNotification { get { return _sessionNotification; } }
        public ISession SessionNotificationException { get { return _sessionNotificationException; } }
        public ISession SessionNotificationExceptionPool { get { return _sessionNotificationExceptionPool; } }

        public ISession SessionArd { get { return _sessionArd; } }
        public ISession SessionArdException { get { return _sessionArdException; } }
        public ISession SessionArdExceptionPool { get { return _sessionArdExceptionPool; } }

        public ISession SessionReverseJob { get { return _sessionReverseJob; } }
        public ISession SessionReverseJobException { get { return _sessionReverseJobException; } }
        public ISession SessionReverseJobExceptionPool { get { return _sessionReverseJobExceptionPool; } }

        public ISession SessionDmz { get { return _sessionDmz; } }

        public ISession SessionMz { get { return _sessionMz; } }

        public ISession SessionReply { get { return _sessionReply; } }

        public ISession SessionProxyException { get { return _sessionProxyException; } }

        public ISession SessionBtmException { get { return _sessionBtmException; } }

        public ISession SessionBtmExceptionPool { get { return _sessionBtmExceptionPool; } }

        public ISession SessionEsbAsyncRequest { get { return _sessionEsbAsyncRequest; } }

        public ISession SessionEndpointLogs { get { return _sessionEndpointLogs; } }


        public ConcurrentDictionary<string, IAsyncMessageHelper> ResponseBuffer { get; set; }

        public string ClientId
        {
            set { clientId = value; }
            get { return clientId; }
        }

        public bool AutoStartup
        {
            set { this.autoStartup = value; }
        }

        public bool IsRunning
        {
            get
            {
                lock (lifecycleMonitor)
                {
                    return (running && RunningAllowed);
                }
            }
        }

        protected bool RunningAllowed
        {
            get
            {
                return true;
            }
        }

        public bool Active
        {
            get
            {
                lock (this.lifecycleMonitor)
                {
                    return this.active;
                }
            }
        }

        public IConnection SharedConnection
        {
            get
            {
                if (!SharedConnectionEnabled)
                {
                    throw new InvalidOperationException("This listener container does not maintain a shared IConnection");
                }
                lock (this.sharedConnectionMonitor)
                {
                    if (this.sharedConnection == null)
                        throw new SharedConnectionNotInitializedException("This listener container's shared Connection has not been initialized yet");
                    return this.sharedConnection;
                }
            }
        }
        public IExceptionListener ExceptionListener
        {
            get { return exceptionListener; }
            set { exceptionListener = value; }
        }

        public TimeSpan RecoveryInterval
        {
            set { recoveryInterval = value; }
        }

        public TimeSpan MaxRecoveryTime
        {
            set { maxRecoveryTime = value; }
        }

        public int WaitOnExceptionRecoveryTime
        {
            set { waitOnExceptionRecoveryTime = value; }
        }

        public TimeSpan RequestInsertWaitTime
        {
            set { requestInsertWaitTime = value; }
        }

        public AcknowledgementMode AckMode
        {
            set { ackMode = value; }
        }

        protected bool SharedConnectionEnabled
        {
            get { return true; }
        }

        public bool IsUseMemoryCache
        {
            set { isUseMemoryCache = value; }
        }
        public IMemoryCache MemoryCache
        {
            set { memoryCache = value; }
        }

        #endregion

        #region Method
        public void Initialize(IConnectionFactory connectionFactory)
        {
            try
            {
                lock (this.lifecycleMonitor)
                {
                    this.ConnectionFactory = connectionFactory;
                    this.active = true;
                    Monitor.PulseAll(this.lifecycleMonitor);
                }

                if (this.autoStartup)
                    DoStart();

                DoInitialize();

            }
            catch (Exception ex)
            {
                lock (this.sharedConnectionMonitor)
                {
                    ConnectionFactoryUtils.ReleaseConnection(sharedConnection, ConnectionFactory, autoStartup);
                }
                logger.LogError(ex, ex.Message);
                throw;
            }
        }

        protected void DoInitialize()
        {
            EstablishSharedConnection();
            InitializeObject();
        }

        protected void DoStart()
        {
            if (SharedConnectionEnabled)
                EstablishSharedConnection();

            lock (this.lifecycleMonitor)
            {
                running = true;
                Monitor.PulseAll(this.lifecycleMonitor);
            }
            if (SharedConnectionEnabled)
                StartSharedConnection();

        }

        protected void InitializeObject()
        {
            lock (objectMonitor)
            {
                ClearObjects();
                CreateObjects();
            }
        }

        protected void CreateObjects()
        {
            _sessionTransactions = sharedConnection.CreateSession(ackMode);

            _sessionBtmException = sharedConnection.CreateSession(ackMode);//todo: comment this line
            _sessionBtmExceptionPool = sharedConnection.CreateSession(ackMode);//todo: comment this line

            _sessionReverseTransactions = sharedConnection.CreateSession(ackMode);//todo?

            _sessionNotification = sharedConnection.CreateSession(ackMode);//todo?
            _sessionNotificationException = sharedConnection.CreateSession(ackMode);//todo?
            _sessionNotificationExceptionPool = sharedConnection.CreateSession(ackMode);//todo?

            _sessionArd = sharedConnection.CreateSession(ackMode);//todo?
            _sessionArdException = sharedConnection.CreateSession(ackMode);//todo?
            _sessionArdExceptionPool = sharedConnection.CreateSession(ackMode);//todo?

            _sessionReverseJob = sharedConnection.CreateSession(ackMode);//todo?
            _sessionReverseJobException = sharedConnection.CreateSession(ackMode);//todo?
            _sessionReverseJobExceptionPool = sharedConnection.CreateSession(ackMode);//todo?


            _sessionReply = sharedConnection.CreateSession(ackMode);//todo??
            _sessionConsumer = sharedConnection.CreateSession(ackMode);//todo??

            _sessionDmz = sharedConnection.CreateSession(ackMode);
            _sessionMz = sharedConnection.CreateSession(ackMode);
            _sessionProxyException = sharedConnection.CreateSession(ackMode);
            _sessionEsbAsyncRequest = sharedConnection.CreateSession(ackMode);
            _sessionEndpointLogs = sharedConnection.CreateSession(ackMode);

            IDestination _destinationDmz = SessionUtil.GetDestination(_sessionDmz, QueueExecutorZoneManager.Get(ActiveMqQueueName.Dmz).QueueName);
            IDestination _destinationTransactions = SessionUtil.GetDestination(_sessionTransactions, QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions).QueueName);
            IDestination _destinationReverseTransactions = SessionUtil.GetDestination(_sessionReverseTransactions, QueueExecutorZoneManager.Get(ActiveMqQueueName.Reversetransactions).QueueName);

            IDestination _destinationNotification = SessionUtil.GetDestination(_sessionNotification, QueueExecutorZoneManager.Get(ActiveMqQueueName.Notifications).QueueName);
            //IDestination _destinationNotificationException = SessionUtil.GetDestination(_sessionNotificationException, ActiveMqQueueName.NotificationExceptions.ToString());
            //IDestination _destinationNotificationExceptionPool = SessionUtil.GetDestination(_sessionNotificationExceptionPool, ActiveMqQueueName.NotificationExceptionPool.ToString());

            IDestination _destinationArd = SessionUtil.GetDestination(_sessionArd, QueueExecutorZoneManager.Get(ActiveMqQueueName.Ard).QueueName);
            //IDestination _destinationArdException = SessionUtil.GetDestination(_sessionArdException, ActiveMqQueueName.ArdExceptions.ToString());
            //IDestination _destinationArdExceptionPool = SessionUtil.GetDestination(_sessionArdExceptionPool, ActiveMqQueueName.ArdExceptionPool.ToString());

            IDestination _destinationReverseJob = SessionUtil.GetDestination(_sessionReverseJob, QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseJobs).QueueName);
            // IDestination _destinationReverseJobException = SessionUtil.GetDestination(_sessionReverseJobException, ActiveMqQueueName.ReverseJobExceptions.ToString());
            //IDestination _destinationReverseJobExceptionPool = SessionUtil.GetDestination(_sessionReverseJobExceptionPool, ActiveMqQueueName.ReverseJobExceptionPool.ToString());


            IDestination _destinationMz = SessionUtil.GetDestination(_sessionMz, QueueExecutorZoneManager.Get(ActiveMqQueueName.Mz).QueueName);
            IDestination _destinationProxyEx = SessionUtil.GetDestination(_sessionProxyException, QueueExecutorZoneManager.Get(ActiveMqQueueName.ProxyException).QueueName);
            IDestination _destinationBtmEx = SessionUtil.GetDestination(_sessionBtmException, QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmException).QueueName);
            IDestination _destinationBtmExceptionPool = SessionUtil.GetDestination(_sessionBtmExceptionPool, QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmExceptionPool).QueueName);
            IDestination _destinationEsbAsyncRequest = SessionUtil.GetDestination(_sessionEsbAsyncRequest, $"{QueueExecutorZoneManager.Get(ActiveMqQueueName.EsbAsyncRequest).QueueName}-{Environment.MachineName}");

            IDestination _destinationEndpointLogs = SessionUtil.GetDestination(_sessionEndpointLogs, QueueExecutorZoneManager.Get(ActiveMqQueueName.EndpointLogs).QueueName);

            _producerDmz = _sessionDmz.CreateProducer(_destinationDmz);
            _producerDmz.DeliveryMode = MsgDeliveryMode.NonPersistent;

            _producerTransactions = _sessionTransactions.CreateProducer(_destinationTransactions);
            _producerTransactions.DeliveryMode = MsgDeliveryMode.Persistent;

            _producerReverseTransactions = _sessionReverseTransactions.CreateProducer(_destinationReverseTransactions);
            _producerReverseTransactions.DeliveryMode = MsgDeliveryMode.NonPersistent;

            #region notifications
            _producerNotification = _sessionNotification.CreateProducer(_destinationNotification);
            _producerNotification.DeliveryMode = MsgDeliveryMode.Persistent;

            //_producerNotificationException = _sessionNotificationException.CreateProducer(_destinationNotificationException);
            //_producerNotificationException.DeliveryMode = MsgDeliveryMode.Persistent;

            // _producerNotificationExceptionPool = _sessionNotificationExceptionPool.CreateProducer(_destinationNotificationExceptionPool);
            //_producerNotificationExceptionPool.DeliveryMode = MsgDeliveryMode.Persistent;

            #endregion

            #region ard
            _producerArd = _sessionArd.CreateProducer(_destinationArd);
            _producerArd.DeliveryMode = MsgDeliveryMode.Persistent;

            //_producerArdException = _sessionArdException.CreateProducer(_destinationArdException);
            //_producerArdException.DeliveryMode = MsgDeliveryMode.Persistent;

            //_producerArdExceptionPool = _sessionArdExceptionPool.CreateProducer(_destinationArdExceptionPool);
            //_producerArdExceptionPool.DeliveryMode = MsgDeliveryMode.Persistent;
            #endregion

            #region reverseJob

            _producerReverseJob = _sessionReverseJob.CreateProducer(_destinationReverseJob);
            _producerReverseJob.DeliveryMode = MsgDeliveryMode.Persistent;

            //_producerReverseJobException = _sessionReverseJobException.CreateProducer(_destinationReverseJobException);
            //_producerReverseJobException.DeliveryMode = MsgDeliveryMode.Persistent;

            //_producerReverseJobExceptionPool = _sessionReverseJobExceptionPool.CreateProducer(_destinationReverseJobExceptionPool);
            //_producerReverseJobExceptionPool.DeliveryMode = MsgDeliveryMode.Persistent;

            #endregion

            _producerMz = _sessionMz.CreateProducer(_destinationMz);
            _producerMz.DeliveryMode = MsgDeliveryMode.NonPersistent;

            _producerReply = _sessionReply.CreateProducer();
            _producerReply.DeliveryMode = MsgDeliveryMode.NonPersistent;

            _producerProxyException = _sessionProxyException.CreateProducer(_destinationProxyEx);
            _producerProxyException.DeliveryMode = MsgDeliveryMode.Persistent;

            _producerBtmException = _sessionBtmException.CreateProducer(_destinationBtmEx);
            _producerBtmException.DeliveryMode = MsgDeliveryMode.Persistent;

            _producerBtmExceptionPool = _sessionBtmException.CreateProducer(_destinationBtmExceptionPool);
            _producerBtmExceptionPool.DeliveryMode = MsgDeliveryMode.Persistent;

            _producerEsbAsyncRequest = _sessionEsbAsyncRequest.CreateProducer(_destinationEsbAsyncRequest);
            _producerEsbAsyncRequest.DeliveryMode = MsgDeliveryMode.Persistent;

            _producerEndpointLogs = _sessionEndpointLogs.CreateProducer(_destinationEndpointLogs);
            _producerEndpointLogs.DeliveryMode = MsgDeliveryMode.Persistent;

            //_tempQueue = _sessionReply.CreateTemporaryQueue();
            //_responseConsumer = _sessionConsumer.CreateConsumer(_tempQueue);

            //if (isUseMemoryCache)
            //{
            //    _responseConsumer.Listener += delegate (IMessage message)
            //    {
            //        logger.LogTrace($"OnMessageDelegateFire{message.NMSCorrelationID}");    
            //        message.Acknowledge();
            //        logger.LogTrace($"OnMessageDelegateAck{message.NMSCorrelationID}");
            //        var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
            //        logger.LogTrace($"GetMemcacheVal{message.NMSCorrelationID}");
            //        memoryCache.Remove(message.NMSCorrelationID);
            //        logger.LogTrace($"RemoveMemcacheVal{message.NMSCorrelationID}");
            //        asyncMessageHelper.Message = message;
            //        asyncMessageHelper.Trigger.Release();
            //        logger.LogTrace($"TriggerReleased{message.NMSCorrelationID}");

            //    };
            //}
            //else
            //{
            //    _responseConsumer.Listener += delegate (IMessage message)
            //    {
            //        logger.LogTrace($"OnMessageDelegateFire{message.NMSCorrelationID}");

            //        message.Acknowledge();
            //        logger.LogTrace($"OnMessageDelegateAck{message.NMSCorrelationID}");

            //        lock (ResponseBuffer)
            //        {
            //            logger.LogTrace($"GetBuffer{message.NMSCorrelationID}");

            //            if (ResponseBuffer.TryRemove(message.NMSCorrelationID, out IAsyncMessageHelper asyncMessageHelper))
            //            {
            //                logger.LogTrace($"RemoveBuffer{message.NMSCorrelationID}");
            //                asyncMessageHelper.Message = message;
            //                asyncMessageHelper.Trigger.Release();
            //                logger.LogTrace($"TriggerReleased{message.NMSCorrelationID}");

            //                //ResponseBuffer.Remove(message.NMSCorrelationID);
            //            }
            //        }
            //    };
            //}
        }

        public (IMessageProducer, ISession) GetMessageProducersAndSession(QueueExecutorZone queueName)
        {
            var isExists = _messageProducers.TryGetValue(queueName.QueueName, out var producer);
            if (isExists)
                return producer;

            ISession session = sharedConnection.CreateSession(ackMode);
            IDestination destination = SessionUtil.GetDestination(session, queueName.QueueName);
            IMessageProducer messageProducer = session.CreateProducer(destination);

            _messageProducers.TryAdd(queueName.QueueName, (messageProducer, session));
            return (messageProducer, session);
        }

        protected void ClearObjects()
        {
            try
            {
                if (_producerDmz != null)
                {
                    _producerDmz.Close();
                    _producerDmz.Dispose();
                }

                if (_producerTransactions != null)
                {
                    _producerTransactions.Close();
                    _producerTransactions.Dispose();
                }

                if (_producerReverseTransactions != null)
                {
                    _producerReverseTransactions.Close();
                    _producerReverseTransactions.Dispose();
                }

                #region notification
                if (_producerNotification != null)
                {
                    _producerNotification.Close();
                    _producerNotification.Dispose();
                }

                if (_producerNotificationException != null)
                {
                    _producerNotificationException.Close();
                    _producerNotificationException.Dispose();
                }

                if (_producerNotificationExceptionPool != null)
                {
                    _producerNotificationExceptionPool.Close();
                    _producerNotificationExceptionPool.Dispose();
                }

                #endregion

                #region ard
                if (_producerArd != null)
                {
                    _producerArd.Close();
                    _producerArd.Dispose();
                }

                if (_producerArdException != null)
                {
                    _producerArdException.Close();
                    _producerArdException.Dispose();
                }

                if (_producerArdExceptionPool != null)
                {
                    _producerArdExceptionPool.Close();
                    _producerArdExceptionPool.Dispose();
                }

                #endregion

                #region reverseJob
                if (_producerReverseJob != null)
                {
                    _producerReverseJob.Close();
                    _producerReverseJob.Dispose();
                }

                if (_producerReverseJobException != null)
                {
                    _producerReverseJobException.Close();
                    _producerReverseJobException.Dispose();
                }

                if (_producerReverseJobExceptionPool != null)
                {
                    _producerReverseJobExceptionPool.Close();
                    _producerReverseJobExceptionPool.Dispose();
                }

                #endregion

                if (_producerMz != null)
                {
                    _producerMz.Close();
                    _producerMz.Dispose();
                }

                if (_producerReply != null)
                {
                    _producerReply.Close();
                    _producerReply.Dispose();
                }

                if (_producerProxyException != null)
                {
                    _producerProxyException.Close();
                    _producerProxyException.Dispose();
                }

                if (_producerBtmException != null)
                {
                    _producerBtmException.Close();
                    _producerBtmException.Dispose();
                }

                if (_producerBtmExceptionPool != null)
                {
                    _producerBtmExceptionPool.Close();
                    _producerBtmExceptionPool.Dispose();
                }

                if (_producerEsbAsyncRequest != null)
                {
                    _producerEsbAsyncRequest.Close();
                    _producerEsbAsyncRequest.Dispose();
                }

                if (_producerEndpointLogs != null)
                {
                    _producerEndpointLogs.Close();
                    _producerEndpointLogs.Dispose();
                }

                if (_responseConsumer != null)
                {
                    _responseConsumer.Close();
                    _responseConsumer.Dispose();
                }

                if (_sessionDmz != null)
                {
                    _sessionDmz.Close();
                    _sessionDmz.Dispose();
                }

                if (_sessionTransactions != null)
                {
                    _sessionTransactions.Close();
                    _sessionTransactions.Dispose();
                }

                if (_sessionReverseTransactions != null)
                {
                    _sessionReverseTransactions.Close();
                    _sessionReverseTransactions.Dispose();
                }

                #region notification
                if (_sessionNotification != null)
                {
                    _sessionNotification.Close();
                    _sessionNotification.Dispose();
                }

                if (_sessionNotificationException != null)
                {
                    _sessionNotificationException.Close();
                    _sessionNotificationException.Dispose();
                }

                if (_sessionNotificationExceptionPool != null)
                {
                    _sessionNotificationExceptionPool.Close();
                    _sessionNotificationExceptionPool.Dispose();
                }
                #endregion

                #region ard
                if (_sessionArd != null)
                {
                    _sessionArd.Close();
                    _sessionArd.Dispose();
                }

                if (_sessionArdException != null)
                {
                    _sessionArdException.Close();
                    _sessionArdException.Dispose();
                }

                if (_sessionArdExceptionPool != null)
                {
                    _sessionArdExceptionPool.Close();
                    _sessionArdExceptionPool.Dispose();
                }
                #endregion

                #region reverseJob
                if (_sessionReverseJob != null)
                {
                    _sessionReverseJob.Close();
                    _sessionReverseJob.Dispose();
                }

                if (_sessionReverseJobException != null)
                {
                    _sessionReverseJobException.Close();
                    _sessionReverseJobException.Dispose();
                }

                if (_sessionReverseJobExceptionPool != null)
                {
                    _sessionReverseJobExceptionPool.Close();
                    _sessionReverseJobExceptionPool.Dispose();
                }
                #endregion

                if (_sessionMz != null)
                {
                    _sessionMz.Close();
                    _sessionMz.Dispose();
                }

                if (_sessionReply != null)
                {
                    _sessionReply.Close();
                    _sessionReply.Dispose();
                }

                if (_sessionConsumer != null)
                {
                    _sessionConsumer.Close();
                    _sessionConsumer.Dispose();
                }

                if (_sessionProxyException != null)
                {
                    _sessionProxyException.Close();
                    _sessionProxyException.Dispose();
                }

                if (_sessionBtmException != null)
                {
                    _sessionBtmException.Close();
                    _sessionBtmException.Dispose();
                }

                if (_sessionBtmExceptionPool != null)
                {
                    _sessionBtmExceptionPool.Close();
                    _sessionBtmExceptionPool.Dispose();
                }

                if (_sessionEsbAsyncRequest != null)
                {
                    _sessionEsbAsyncRequest.Close();
                    _sessionEsbAsyncRequest.Dispose();
                }

                if (_sessionEndpointLogs != null)
                {
                    _sessionEndpointLogs.Close();
                    _sessionEndpointLogs.Dispose();
                }
            }
            catch (Exception ex)
            {
            }
        }

        protected void StartSharedConnection()
        {
            lock (sharedConnectionMonitor)
            {
                if (sharedConnection != null)
                {
                    try
                    {
                        sharedConnectionStarted = true;
                        sharedConnection.Start();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Ignoring Connection start exception - assuming already started");
                    }
                }
            }
        }

        protected void EstablishSharedConnection()
        {
            lock (sharedConnectionMonitor)
            {
                if (sharedConnection == null)
                {
                    sharedConnection = CreateSharedConnection();
                    logger.LogInformation("Established shared NMS Connection");
                }
            }
        }

        protected IConnection CreateSharedConnection()
        {
            IConnection con = CreateConnection();
            try
            {
                PrepareSharedConnection(con);
                return con;
            }
            catch (Exception)
            {
                NmsUtils.CloseConnection(con);
                throw;
            }
        }


        protected void PrepareSharedConnection(IConnection connection)
        {
            if (ClientId != null)
            {
                connection.ClientId = ClientId;
            }

            connection.ExceptionListener += OnException;

        }


        public void OnException(Exception exception)
        {
            InvokeExceptionListener(exception);

            logger.LogInformation("Trying to recover from NMS Connection exception: " + exception);
            try
            {
                RefreshConnectionUntilSuccessful();
                InitializeObject();
                logger.LogInformation("Successfully refreshed NMS Connection");
            }
            catch (RecoveryTimeExceededException ex)
            {
                logger.LogError(ex, "Failed to recover NMS Connection");
                throw;
            }
            catch (Exception recoverEx)
            {
                logger.LogError(recoverEx, "Failed to recover NMS Connection");
                throw;
            }
        }

        protected void RefreshConnectionUntilSuccessful()
        {
            TimeSpan totalTryTime = new TimeSpan();
            while (IsRunning)
            {
                try
                {
                    RefreshSharedConnection();
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Could not refresh Connection - retrying in " + recoveryInterval);
                }

                if (totalTryTime > maxRecoveryTime)
                {
                    logger.LogInformation("Could not refresh Connection after " + totalTryTime + ".  Stopping reconnection attempts.");
                    new RecoveryTimeExceededException("Could not recover after " + totalTryTime);
                }

                DateTime startTime = DateTime.Now;
                SleepInBetweenRecoveryAttempts();
                TimeSpan sleepTimeSpan = DateTime.Now - startTime;
                totalTryTime += sleepTimeSpan;
            }
        }

        protected void RefreshSharedConnection()
        {
            lock (sharedConnectionMonitor)
            {
                if (createCon == null || createCon?.AddMilliseconds(waitOnExceptionRecoveryTime) <= DateTime.Now)
                {
                    createCon = DateTime.Now;
                    ConnectionFactoryUtils.ReleaseConnection(sharedConnection, ConnectionFactory, sharedConnectionStarted);
                    sharedConnection = CreateSharedConnection();
                    if (sharedConnectionStarted)
                    {
                        sharedConnection.Start();
                    }
                }
            }
        }


        protected void SleepInBetweenRecoveryAttempts()
        {
            Thread.Sleep(recoveryInterval);
        }

        public void Shutdown()
        {
            logger.LogInformation("Shutting down message listener container");
            bool wasRunning = false;
            lock (this.lifecycleMonitor)
            {
                wasRunning = this.running;
                this.running = false;
                this.active = false;
                Monitor.PulseAll(this.lifecycleMonitor);
            }

            if (wasRunning)
            {
                if (SharedConnectionEnabled)
                {
                    try
                    {
                        StopSharedConnection();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Could not stop NMS Connection on shutdown");
                    }
                }
            }

            lock (this.sharedConnectionMonitor)
            {
                ConnectionFactoryUtils.ReleaseConnection(this.sharedConnection, ConnectionFactory, false);
            }
        }

        protected void StopSharedConnection()
        {
            lock (this.sharedConnectionMonitor)
            {
                if (this.sharedConnection != null)
                {
                    try
                    {
                        this.sharedConnectionStarted = false;
                        this.sharedConnection.Stop();
                    }
                    catch (System.InvalidOperationException ex)
                    {
                        logger.LogError(ex, "Ignoring Connection stop exception - assuming already stopped");
                    }
                }
            }
        }


        protected void InvokeExceptionListener(Exception ex)
        {
            IExceptionListener exListener = ExceptionListener;
            if (exListener != null)
                exListener.OnException(ex);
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
        #endregion
    }
}
