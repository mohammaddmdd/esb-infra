using Apache.NMS;
using Apache.NMS.Util;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Exceptions;
using ServiceBus.QueueProvider.Interfaces;
using Spring.Messaging.Nms.Connections;
using Spring.Messaging.Nms.Core;
using Spring.Messaging.Nms.Support;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace ServiceBus.QueueProvider.Models
{
    public class ActiveMqEsbResponseCommon : NmsAccessor, IActiveMqEsbResponseCommon
    {
        public ActiveMqEsbResponseCommon(ILogger<ActiveMqEsbResponseCommon> _logger)
        {
            logger = _logger;
            ResponseBuffer = new ConcurrentDictionary<string, IAsyncMessageHelper>();

        }
        public IMessageConsumer ResponseConsumer { get { return _responseConsumer; } }
        public ISession SessionResponse { get { return _sessionResponse; } }


        public ConcurrentDictionary<string, IAsyncMessageHelper> ResponseBuffer { get; set; }
        protected object lifecycleMonitor = new object();
        private bool running = false;
        private volatile bool active = false;
        private AcknowledgementMode ackMode;
        private IExceptionListener exceptionListener;
        private TimeSpan recoveryInterval = new TimeSpan(0, 0, 0, 1, 0);
        private TimeSpan maxRecoveryTime = new TimeSpan(0, 0, 1, 0, 0);
        private TimeSpan requestInsertWaitTime;
        private int waitOnExceptionRecoveryTime = 1;
        private bool isUseMemoryCache;
        private IMemoryCache memoryCache;
        private IMessageConsumer _responseConsumer;
        private ISession _sessionResponse;
        public ILogger<ActiveMqEsbResponseCommon> logger;
        protected object sharedConnectionMonitor = new object();
        protected object objectMonitor = new object();
        private IConnection sharedConnection;
        private DateTime? createCon;
        private bool sharedConnectionStarted = false;
        private bool autoStartup = true;
        private string clientId;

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
        public string ClientId
        {
            set { clientId = value; }
            get { return clientId; }
        }

        public AcknowledgementMode AckMode
        {
            set { ackMode = value; }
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
        public TimeSpan RequestInsertWaitTime
        {
            set { requestInsertWaitTime = value; }
        }

        public int WaitOnExceptionRecoveryTime
        {
            set { waitOnExceptionRecoveryTime = value; }
        }
        public bool IsUseMemoryCache
        {
            set { isUseMemoryCache = value; }
        }
        public IMemoryCache MemoryCache
        {
            set { memoryCache = value; }
        }
        protected bool SharedConnectionEnabled
        {
            get { return true; }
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
        protected void InvokeExceptionListener(Exception ex)
        {
            IExceptionListener exListener = ExceptionListener;
            if (exListener != null)
                exListener.OnException(ex);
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
        protected void DoInitialize()
        {
            EstablishSharedConnection();
            InitializeObject();
        }
        protected void InitializeObject()
        {
            lock (objectMonitor)
            {
                ClearObjects();
                CreateObjects();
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

        protected void ClearObjects()
        {
            if (_responseConsumer != null)
            {
                _responseConsumer.Close();
                _responseConsumer.Dispose();
            }
            if (_sessionResponse != null)
            {
                _sessionResponse.Close();
                _sessionResponse.Dispose();
            }

        }

        protected void CreateObjects()
        {
            _sessionResponse = sharedConnection.CreateSession(ackMode);

            IDestination _responseDestination = SessionUtil.GetDestination(_sessionResponse, "ESB#" + SystemSettings.RequestManagerOptions.RefNumberPrefix );
            _responseConsumer = _sessionResponse.CreateConsumer(_responseDestination);

            if (isUseMemoryCache)
            {
                _responseConsumer.Listener += delegate (IMessage message)
                {

                    message.Acknowledge();
                    var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID);
                    memoryCache.Remove(message.NMSCorrelationID);
                    asyncMessageHelper.Message = message;
                    asyncMessageHelper.Trigger.Release();
                };
            }
            else
            {
                _responseConsumer.Listener += delegate (IMessage message)
                {
                    message.Acknowledge();
                    lock (ResponseBuffer)
                    {
                        if (ResponseBuffer.TryRemove(message.NMSCorrelationID, out IAsyncMessageHelper asyncMessageHelper))
                        {
                            asyncMessageHelper.Message = message;
                            asyncMessageHelper.Trigger.Release();
                            //ResponseBuffer.Remove(message.NMSCorrelationID);
                        }
                    }
                };
            }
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
        public void Shutdown()
        {
            throw new NotImplementedException();
        }
    }
}
