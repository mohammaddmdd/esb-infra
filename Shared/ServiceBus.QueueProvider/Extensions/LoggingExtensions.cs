using Microsoft.Extensions.Logging;
using System;

namespace ServiceBus.QueueProvider.Extensions
{
    public static class QueueLoggingExtensions
    {
        private static readonly Action<ILogger, string, Exception, Exception> _manageQueueException;
        private static readonly Action<ILogger, string, Exception> _manageQueueInfo;
        private static readonly Action<ILogger, string, Exception, Exception> _manageQueueTimeoutException;


        private static int _prefixEventId = 2000;

        static QueueLoggingExtensions()
        {
            _manageQueueException = LoggerMessage.Define<string,Exception>(
               LogLevel.Error,
               new EventId(_prefixEventId + 11, "ManageQueueException"),
               "Manage Queue Final Exception:{ExceptionMessage}"
               + "exception occured: {@Exception}");

            _manageQueueInfo = LoggerMessage.Define<string>(
              LogLevel.Debug,
              new EventId(_prefixEventId + 12, "Queue Information"),
              "Queue Information:{ManageQueueInfo}");

            _manageQueueTimeoutException = LoggerMessage.Define<string, Exception>(
              LogLevel.Warning,
              new EventId(_prefixEventId + 13, "ManageQueueTimeoutException"),
              "Queue Timeout:{TimeoutExceptionMessage}"
              + "exception occured: {@Exception}");
        }
        public static void ManageQueueException(this ILogger logger, string exceptionMessage,Exception ex, Exception _ex=null)
        {
            _manageQueueException(logger, exceptionMessage, ex, _ex);
        }

        public static void ManageQueueInfo(this ILogger logger, string queueInfo)
        {
            _manageQueueInfo(logger, queueInfo, null);
        }
        public static void ManageQueueTimeoutException(this ILogger logger, string timeoutExceptionMessage, Exception exception = null, Exception _exception = null)
        {
            _manageQueueTimeoutException(logger, timeoutExceptionMessage, exception, _exception);
        }
    }
}
