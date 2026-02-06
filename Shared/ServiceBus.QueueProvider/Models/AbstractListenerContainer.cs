using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Exceptions;
using Spring.Context;
using Spring.Messaging.Nms.Connections;
using Spring.Messaging.Nms.Support;
using Spring.Messaging.Nms.Support.Destinations;
using Spring.Objects.Factory;
using System;

namespace ServiceBus.QueueProvider.Models
{
    public abstract class AbstractListenerContainer : NmsDestinationAccessor, ILifecycle, IObjectNameAware, IDisposable
    {
        #region Fields
        public ILogger logger;

        public QueueConfiguration options;

        private String clientId;

        private bool autoStartup = true;

        private string objectName;

        private IConnection sharedConnection;

        private bool sharedConnectionStarted = false;

        protected object sharedConnectionMonitor = new object();

        private volatile bool active = false;

        private bool running = false;

        protected object lifecycleMonitor = new object();

        #endregion


        public string ClientId
        {
            set { clientId = value; }
            get { return clientId; }
        }

        public virtual bool AutoStartup
        {
            set { this.autoStartup = value; }
        }

        public string ObjectName
        {
            set { objectName = value; }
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

        protected virtual bool RunningAllowed
        {
            get
            {
                return true;
            }
        }

        public virtual bool Active
        {
            get
            {
                lock (this.lifecycleMonitor)
                {
                    return this.active;
                }
            }
        }

        protected abstract bool SharedConnectionEnabled { get; }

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

        public override void AfterPropertiesSet()
        {
            base.AfterPropertiesSet();
            ValidateConfiguration();
            Initialize();
        }

        protected virtual void ValidateConfiguration()
        {

        }

        public void Dispose()
        {
            Shutdown();
        }

        public virtual void Initialize()
        {
            try
            {
                lock (this.lifecycleMonitor)
                {
                    this.active = true;
                    System.Threading.Monitor.PulseAll(this.lifecycleMonitor);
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

        public virtual void Shutdown()
        {
            logger.LogInformation("Shutting down message listener container");
            bool wasRunning = false;
            lock (this.lifecycleMonitor)
            {
                wasRunning = this.running;
                this.running = false;
                this.active = false;
                System.Threading.Monitor.PulseAll(this.lifecycleMonitor);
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
            try
            {
                DoShutdown();
            }
            finally
            {
                lock (this.sharedConnectionMonitor)
                {
                    ConnectionFactoryUtils.ReleaseConnection(this.sharedConnection, ConnectionFactory, false);
                }
            }
        }

        public void Start()
        {
            DoStart();
        }

        protected virtual void DoStart()
        {
            if (SharedConnectionEnabled)
                EstablishSharedConnection();

            lock (this.lifecycleMonitor)
            {
                running = true;
                System.Threading.Monitor.PulseAll(this.lifecycleMonitor);
            }
            if (SharedConnectionEnabled)
                StartSharedConnection();
        }

        public void Stop()
        {
            DoStop();
        }

        protected virtual void DoStop()
        {
            lock (this.lifecycleMonitor)
            {
                this.running = false;
                System.Threading.Monitor.PulseAll(this.lifecycleMonitor);
            }

            if (SharedConnectionEnabled)
                StopSharedConnection();
        }

        protected abstract void DoInitialize();

        protected abstract void DoShutdown();

        protected virtual void EstablishSharedConnection()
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

        protected void RefreshSharedConnection()
        {
            lock (sharedConnectionMonitor)
            {
                ConnectionFactoryUtils.ReleaseConnection(sharedConnection, ConnectionFactory, sharedConnectionStarted);
                sharedConnection = CreateSharedConnection();
                if (sharedConnectionStarted)
                {
                    sharedConnection.Start();
                }
            }
        }


        protected virtual IConnection CreateSharedConnection()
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


        protected virtual void PrepareSharedConnection(IConnection connection)
        {
            if (ClientId != null)
            {
                connection.ClientId = ClientId;
            }
        }


        protected virtual void StartSharedConnection()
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

        protected virtual void StopSharedConnection()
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

    }
}
