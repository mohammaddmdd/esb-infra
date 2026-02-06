using Apache.NMS;
using Microsoft.Extensions.Logging;
using Spring.Messaging.Nms.Core;
using Spring.Messaging.Nms.Support;
using Spring.Util;
using System;

namespace ServiceBus.QueueProvider.Models
{
    public abstract class AbstractMessageListenerContainer : AbstractListenerContainer
    {

        #region Fields

        private object destination;

        private String messageSelector;

        private object messageListener;

        private bool subscriptionDurable = false;

        private string durableSubscriptionName;

        private IExceptionListener exceptionListener;

        private IErrorHandler errorHandler;

        private bool exposeListenerISession = true;

        private bool acceptMessagesWhileStopping = false;

        #endregion

        #region Properties
        public IDestination Destination
        {
            get
            {
                return (this.destination is IDestination ? (IDestination)this.destination : null);
            }
            set
            {
                AssertUtils.ArgumentNotNull(value, "destination");
                destination = value;
                if (destination is ITopic && !(destination is IQueue))
                {
                    PubSubDomain = true;
                }

            }
        }

        public string DestinationName
        {
            get
            {
                return (this.destination is string ? (string)this.destination : null);

            }
            set
            {
                AssertUtils.ArgumentNotNull(value, "destinationName must not be null");
                this.destination = value;
            }
        }

        public string MessageSelector
        {
            get { return messageSelector; }
            set { messageSelector = value; }
        }

        public object MessageListener
        {
            set
            {
                CheckMessageListener(value);
                if (durableSubscriptionName == null)
                {
                    durableSubscriptionName = value.GetType().FullName;
                }
                messageListener = value;
            }
            get
            {
                return messageListener;
            }
        }

        public bool SubscriptionDurable
        {
            get { return subscriptionDurable; }
            set { subscriptionDurable = value; }
        }

        public string DurableSubscriptionName
        {
            get
            {
                return durableSubscriptionName;
            }
            set
            {
                AssertUtils.ArgumentNotNull(value, "durableSubscriptionName must not be null");
                durableSubscriptionName = value;
            }
        }

        public IExceptionListener ExceptionListener
        {
            get { return exceptionListener; }
            set { exceptionListener = value; }
        }

        public IErrorHandler ErrorHandler
        {
            set { errorHandler = value; }
        }

        public bool ExposeListenerSession
        {
            get { return exposeListenerISession; }
            set { exposeListenerISession = value; }
        }

        public bool AcceptMessagesWhileStopping
        {
            get { return acceptMessagesWhileStopping; }
            set { acceptMessagesWhileStopping = value; }
        }

        #endregion        

        #region  methods for listeners

        public virtual void ExecuteListener(ISession session, IMessage message)
        {
            try
            {
                DoExecuteListener(session, message);
            }
            catch (Exception ex)
            {
                HandleListenerException(ex);
            }
        }

        protected virtual void DoExecuteListener(ISession session, IMessage message)
        {
            if (!AcceptMessagesWhileStopping && !IsRunning)
            {
                logger.LogInformation("Rejecting received message because of the listener container " + "having been stopped in the meantime: " + message);
                RollbackIfNecessary(session);
                throw new ApplicationException();
            }
            try
            {
                InvokeListener(session, message);
            }
            catch (Exception ex)
            {
                RollbackOnExceptionIfNecessary(session, ex);
                throw;
            }
            CommitIfNecessary(session, message);
        }

        protected virtual void InvokeListener(ISession session, IMessage message)
        {
            object listener = MessageListener;
            if (listener is Spring.Messaging.Nms.Listener.ISessionAwareMessageListener)
                DoInvokeListener((Spring.Messaging.Nms.Listener.ISessionAwareMessageListener)listener, session, message);
            else if (listener is IMessageListener)
                DoInvokeListener((IMessageListener)listener, message);
            else if (listener != null)
                throw new ArgumentException("Only IMessageListener and ISessionAwareMessageListener supported");
            else
                throw new InvalidOperationException("No message listener specified - see property MessageListener");
        }

        protected virtual void DoInvokeListener(Spring.Messaging.Nms.Listener.ISessionAwareMessageListener listener, ISession session, IMessage message)
        {
            IConnection conToClose = null;
            ISession sessionToClose = null;
            try
            {
                ISession sessionToUse = session;
                if (!ExposeListenerSession)
                {
                    conToClose = CreateConnection();
                    sessionToClose = CreateSession(conToClose);
                    sessionToUse = sessionToClose;
                }

                logger.LogInformation("Invoking listener with message of type [" + message.GetType() + "] and session [" + sessionToUse + "]");

                listener.OnMessage(message, sessionToUse);
                if (sessionToUse != session)
                {
                    if (sessionToUse.Transacted && SessionTransacted)
                        NmsUtils.CommitIfNecessary(sessionToUse);
                }
            }
            finally
            {
                NmsUtils.CloseSession(sessionToClose);
                NmsUtils.CloseConnection(conToClose);
            }
        }

        protected virtual void DoInvokeListener(IMessageListener listener, IMessage message)
        {
            listener.OnMessage(message);
        }

        protected virtual bool IsSessionLocallyTransacted(ISession session)
        {
            return SessionTransacted;
        }

        protected virtual void RollbackIfNecessary(ISession session)
        {
            if (session.Transacted && IsSessionLocallyTransacted(session))
                NmsUtils.RollbackIfNecessary(session);
            else if (IsClientAcknowledge(session))
                session.Recover();
        }

        protected virtual void RollbackOnExceptionIfNecessary(ISession session, Exception ex)
        {
            try
            {
                if (session.Transacted && IsSessionLocallyTransacted(session))
                {
                    logger.LogInformation("Initiating transaction rollback on application exception");

                    NmsUtils.RollbackIfNecessary(session);
                }
                else if (IsClientAcknowledge(session))
                    session.Recover();
            }
            catch (NMSException)
            {
                logger.LogError(ex, "Application exception overriden by rollback exception");
                throw;
            }
        }

        protected virtual void HandleListenerException(Exception ex)
        {
            if (ex is ApplicationException)
                return;
            if (ex is NMSException)
                InvokeExceptionListener(ex);
            if (Active)
                InvokeErrorHandler(ex);
            else
                logger.LogInformation("Listener exception after container shutdown", ex);
        }

        protected virtual void InvokeErrorHandler(Exception exception)
        {
            if (errorHandler != null)
                errorHandler.HandleError(exception);
            logger.LogInformation(exception, "Execution of NMS message listener failed, and no ErrorHandler has been set.");
        }

        protected virtual void InvokeExceptionListener(Exception ex)
        {
            IExceptionListener exListener = ExceptionListener;
            if (exListener != null)
                exListener.OnException(ex);
        }

        #endregion
        protected override void ValidateConfiguration()
        {
            if (this.destination == null)
            {
                throw new ArgumentException("Property 'destination' or 'DestinationName' is required");
            }
            if (SubscriptionDurable && !PubSubDomain)
            {
                throw new ArgumentException("A durable subscription requires a topic (pub-sub domain)");
            }
        }

        protected virtual void CommitIfNecessary(ISession session, IMessage message)
        {
            if (session.Transacted)
            {
                if (IsSessionLocallyTransacted(session))
                    NmsUtils.CommitIfNecessary(session);
            }
            //else if (IsClientAcknowledge(session))
            //    message.Acknowledge();
        }

        protected virtual void CheckMessageListener(object messageListener)
        {
            AssertUtils.ArgumentNotNull(messageListener, "IMessage Listener can not be null");
            if (!(messageListener is IMessageListener || messageListener is Spring.Messaging.Nms.Listener.ISessionAwareMessageListener))
                throw new ArgumentException("messageListener needs to be of type [" + typeof(IMessageListener).FullName + "] or [" + typeof(Spring.Messaging.Nms.Listener.ISessionAwareMessageListener).FullName + "]");
        }

    }

}
