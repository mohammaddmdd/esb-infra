using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.ExceptionListenerHandlers;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.IBMConsumers
{
    public abstract class IBMConsumerTemplateMethod : IConnectionHolder, IDisposable
    {
        #region properties & constructors
        private IConnectionFactory _connectionFactory;
        private IBMConfig _config;

        protected IConnection Connection;
        protected ISession Session;
        protected IDestination Destination;
        protected ExceptionListenerHandler ExceptionListenerHandler;
        protected string QueueNameWithIndex { get; private set; }
        protected ILogger Logger { get; private set; }

        public IMessageConsumer Consumer { get; protected set; }

        protected void CreateConsumer(string queuenameWithIndex, IConnectionFactory connectionFactory, IBMConfig config, ILogger logger)
        {
            _config = config;
            QueueNameWithIndex = queuenameWithIndex;
            _connectionFactory = connectionFactory;
            Logger = logger;
            Create();
        }
        #endregion
        
        public void OnException(Exception ex)
        {
            Recreate();
        }

        protected void StartConnectionWithGaurd() 
        {
            try
            {
                if (Connection != null)
                    Connection.Start();
                else
                    Logger.LogWarning("can not start null connection");
            }
            catch (XMSException ex)
            {
                Logger?.LogError(ex, $"XMSException Code {ex.ErrorCode} - msg: {ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, $"error prosucer creation. ex : {ex.Message}");
            }
        }
        
        public virtual void Dispose()
        {
            try
            {
                if (Consumer?.MessageListener != null)
                    Consumer.MessageListener = null;

                if (Connection?.ExceptionListener != null)
                    Connection.ExceptionListener = null;

                Consumer?.Close();
                Consumer?.Dispose();

                Destination?.Dispose();

                Session?.Close();
                Session?.Dispose();

                Connection?.Stop();
                Connection?.Close();
                Connection?.Dispose();
            }
            catch (XMSException ex)
            {
                Logger?.LogError(ex, $"error disposing IBMConsumer. msg:{ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, $"error disposing IBMConsumer. msg:{ex.Message}");
            }
        }

        #region private methods

        private void Recreate()
        {
            Create();
            StartConnectionWithGaurd();
        }

        private void Create()
        {
            try
            {
                Connection = _connectionFactory.CreateConnection();
                //if(ExceptionListenerHandler == null)
                //    ExceptionListenerHandler = new ExceptionListenerHandler(Logger, _config.QueueName, this, _config.MaxReconnectionRetryCount);

                //Connection.ExceptionListener = new ExceptionListener(ExceptionListenerHandler.OnException);
                Session = Connection.CreateSession(_config.Transactioned, (AcknowledgeMode)_config.AckMode);
                Destination = Session.CreateQueue(_config.QueueName);
                Consumer = Session.CreateConsumer(Destination);
            }
            catch (XMSException ex)
            {
                Logger.LogError(ex, $"\"XMSException Code {ex.ErrorCode} - msg: {ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"error creating consumer. msg : {ex.Message}");
            }
        }

        #endregion
    }
}
