using Apache.NMS;
using Spring.Collections;
using Spring.Messaging.Nms.Core;
using Spring.Messaging.Nms.Support;
using Spring.Util;
using System;
using System.Threading;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Exceptions;

namespace ServiceBus.QueueProvider.Models
{
    public class ContainerMessageListener : AbstractMessageListenerContainer, IExceptionListener
    {
        public ContainerMessageListener(ILogger _logger)
        {
            logger = _logger;
        }

        #region fields        
        public static string DEFAULT_RECOVERY_INTERVAL = "300ms";

        public static string DEFAULT_MAX_RECOVERY_TIME = "5m";

        private bool pubSubNoLocal = false;

        private int concurrentConsumers = 1;

        private ISet sessions;

        private ISet consumers;

        private object consumersMonitor = new object();

        private TimeSpan recoveryInterval = new TimeSpan(0, 0, 0, 0, 300);

        private TimeSpan maxRecoveryTime = new TimeSpan(0, 0, 1, 0, 0);

        #endregion

        #region Properties       
        public bool PubSubNoLocal
        {
            get { return pubSubNoLocal; }
            set { pubSubNoLocal = value; }
        }

        public int ConcurrentConsumers
        {
            set
            {
                AssertUtils.IsTrue(value > 0, "'ConcurrentConsumer' value must be at least 1 (one)");
                concurrentConsumers = value;
            }
        }

        public TimeSpan RecoveryInterval
        {
            set { recoveryInterval = value; }
        }

        public TimeSpan MaxRecoveryTime
        {
            set { maxRecoveryTime = value; }
        }

        protected override bool SharedConnectionEnabled
        {
            get { return true; }
        }

      
        #endregion

        protected override void ValidateConfiguration()
        {
            base.ValidateConfiguration();
            if (SubscriptionDurable && concurrentConsumers != 1)
            {
                throw new ArgumentException("Only 1 concurrent consumer supported for durable subscription");
            }
        }

        protected override void DoInitialize()
        {
            EstablishSharedConnection();
            InitializeConsumers();
        }

        protected override void DoStart()
        {
            base.DoStart();
            InitializeConsumers();
        }

        protected override void PrepareSharedConnection(IConnection connection)
        {
            base.PrepareSharedConnection(connection);
            connection.ExceptionListener += OnException;
        }

        public void OnException(Exception exception)
        {
            InvokeExceptionListener(exception);
            logger.LogError(exception, "Trying to recover from NMS Connection exception: " + exception.Message);
            try
            {
                lock (consumersMonitor)
                {
                    sessions = null;
                    consumers = null;
                }
                RefreshConnectionUntilSuccessful();
                InitializeConsumers();
                logger.LogInformation("Successfully refreshed NMS Connection");
            }
            catch (RecoveryTimeExceededException ex)
            {
                logger.LogError(ex, "Failed to recover NMS Connection RecoveryTimeExceededException: " + exception.Message);
                throw;
            }
            catch (Exception recoverEx)
            {
                logger.LogError(recoverEx, "Failed to recover NMS Connection: " + exception.Message);
                throw;
            }
        }

        protected virtual void RefreshConnectionUntilSuccessful()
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

        protected virtual void SleepInBetweenRecoveryAttempts()
        {
            Thread.Sleep(recoveryInterval);
        }

        protected virtual void InitializeConsumers()
        {
            lock (consumersMonitor)
            {
                if (this.consumers == null)
                {
                    this.sessions = new HashedSet();
                    this.consumers = new HashedSet();
                    for (int i = 0; i < this.concurrentConsumers; i++)
                    {
                        var session = CreateSession(SharedConnection);

                        IMessageConsumer consumer = CreateListenerConsumer(session);
                        this.sessions.Add(session);
                        this.consumers.Add(consumer);
                    }
                }
            }
        }


        private IMessageConsumer CreateListenerConsumer(ISession session)
        {
            IDestination destination = Destination;
            if (destination == null)
            {
                destination = ResolveDestinationName(session, DestinationName);
            }
            var consumer = CreateConsumer(session, destination);

            var listener = new SimpleMessageListener(this, session);

            consumer.Listener += listener.OnMessage;
            return consumer;
        }

        protected override void DoShutdown()
        {
            lock (consumersMonitor)
            {
                if (consumers != null)
                {
                    logger.LogInformation("Closing NMS MessageConsumers");
                    foreach (IMessageConsumer messageConsumer in consumers)
                    {
                        NmsUtils.CloseMessageConsumer(messageConsumer);
                    }
                }
                if (sessions != null)
                {
                    logger.LogInformation("Closing NMS Sessions");
                    foreach (ISession session in sessions)
                    {
                        NmsUtils.CloseSession(session);
                    }
                }
                consumers = null;
                sessions = null;
            }
        }

        protected IMessageConsumer CreateConsumer(ISession session, IDestination destination)
        {
            if (PubSubDomain)
            {
                if (SubscriptionDurable && destination is ITopic)
                {
                    return session.CreateDurableConsumer((ITopic)destination, DurableSubscriptionName, MessageSelector, PubSubNoLocal);
                }
                else
                {
                    return session.CreateConsumer(destination, MessageSelector, PubSubNoLocal);
                }
            }
            else
            {
                return session.CreateConsumer(destination, MessageSelector);
            }
        }

        public void InitializeListener()
        {

        }
    }

}
