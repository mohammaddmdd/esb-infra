using IBM.XMS;
using Microsoft.Extensions.Logging;

namespace ServiceBus.QueueProvider.IBM.ExceptionListenerHandlers
{
    public class ExceptionListenerHandler
    {
        #region properties & constructors

        private readonly ILogger _logger;
        private readonly string _queueName;
        private readonly IConnectionHolder _connectionHolder;
        private readonly int _maxRetryCount = 0;
        private int _retryCount = 0;
        
        public ExceptionListenerHandler(ILogger logger, string queueName, IConnectionHolder connectionHolder, int maxRetryCount)
        {
            _logger = logger;
            _queueName = queueName;
            _connectionHolder = connectionHolder;
            _maxRetryCount = maxRetryCount;
        }

        #endregion

        public void OnException(Exception ex)
        {
            _logger.LogError(ex, $"error qname : {_queueName}. msg: {ex.Message}");
            if (ex is not XMSException) return;

            try
            {
                var xmsException = (XMSException)ex;
                _logger.LogError(ex, $" error on ibmMq connection. ex.msg:{xmsException.Message}. linkedEx msg: {xmsException.LinkedException.Message}");
                if(_retryCount >= _maxRetryCount)
                {
                    _logger.LogError($"ibm reconnection reached max retry: {_maxRetryCount}. Q: {_queueName}");
                    return;
                }

                _retryCount++;
                _logger.LogError($"try to reconnect to ibmmq. Qname:{_queueName}. retryCount : {_retryCount}");
                _connectionHolder.OnException(ex);
            }
            catch(XMSException innerException)
            {
                _logger.LogError($" error on ibmMq reconnection - ex.msg:{innerException.Message}. linkedEx msg: {innerException.LinkedException.Message}");
                
            }
            catch (Exception innerException)
            {
               _logger.LogError($"error reconnecting to ibmmq. msg: {innerException.Message}");
            }
        }
    }
}
