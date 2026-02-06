using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.Queue.Producer;
using ServiceBus.QueueProvider.IBM.ExceptionListenerHandlers;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.ConnectionHandler
{
    public class IBMConnectionHandler : IConnectionHolder, IDisposable
    {
        #region properties & constructors
        private readonly ILogger _logger;
        private readonly IBMConnectionConfig _connectionConfig;

        private readonly object _createLockObject = new();
        private readonly object _startLockObject = new();

        private bool _connectionStarted = false;
        private bool _inDisposingState = false;
        
        private readonly List<IRecreatable> Recreatables = [];
        private readonly object _addRecreatableLockObject = new();

        //sensitive resources
        private IConnection _connection;
        private ExceptionListenerHandler _exceptionListenerHandler;

        public IBMConnectionHandler(IBMConnectionConfig connectionConfig, ILogger logger)
        {
            _connectionConfig = connectionConfig;
            _logger = logger;
        }

        #endregion

        public IConnection GetOrCreateConnection()
        {
            try
            {
                if (_inDisposingState) return null;

                if (_connection == null)
                    lock (_createLockObject)
                    {
                        if (_connection == null)
                        {
                            _connection = IBMConnectionFactory.Create(_connectionConfig, _logger);
                            //if (_connection != null)
                            //{
                            //    if (_exceptionListenerHandler == null)
                            //        _exceptionListenerHandler = new ExceptionListenerHandler(_logger, _connectionConfig.Queuename, this, _connectionConfig.MaxReconnectionRetryCount);

                            //    _connection.ExceptionListener = new ExceptionListener(_exceptionListenerHandler.OnException);
                            //}

                        }
                    }

                return _connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"err creating connection. msg: {ex.Message}");
                return null;
            }

        }

        public void AddReceatable(IRecreatable recreatable)
        {
            lock(_addRecreatableLockObject)
            {
                Recreatables.Add(recreatable);
            }
        }

        public void OnException(Exception ex)
        {
            _connection = null;
            GetOrCreateConnection();
            if (_connection == null)
            {
                _logger.LogError("failed to reconnect to ibmmq");
                return;
            }

            Recreatables.ForEach(a => a.Recreate(_connection));
                
            _connectionStarted = false;
            TryToStartConnection();
        }


        public void TryToStartConnection()
        {
            if (_inDisposingState) return;

            if (_connection == null)
            {
                _logger.LogWarning("can not start: connection is null");
                return;
            }

            if (_connectionStarted) return;

            lock (_startLockObject)
            {
                try
                {
                    if (_connectionStarted) return;

                    _connection.Start();
                    _connectionStarted = true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"error start a connection : {ex.Message}");
                    _connectionStarted = false;
                }
            }
        }

        public bool ConnectionStarted()
        {
            if (_inDisposingState) return false;

            return _connectionStarted;
        }

        public void Dispose()
        {
            try
            {
                _inDisposingState = true;
                _connectionStarted = false;
                _connection?.Stop();
                _connection?.Close();
                _connection?.Dispose();
                _connection = null;
            }
            catch (XMSException ex)
            {
                _logger.LogError(ex, $"XMSException Code {ex.ErrorCode} - msg: {ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,$"error disposing IBMConnectionHandler. msg:{ex.Message}");
            }
        }
    }
}
