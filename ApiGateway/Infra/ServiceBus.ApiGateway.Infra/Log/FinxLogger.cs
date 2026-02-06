using Microsoft.Extensions.Logging;
using System;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers;
using LogLevel = ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers.LogLevel;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class FinxLogger: IFinxLogger
    {
        private readonly ILogger _logger;

        public FinxLogger(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger("Finx.Infra");
        }

        public void Error(string message, Exception exception)
        {
            _logger?.LogError(exception, message);
        }

        public void Error(string message)
        {
            _logger?.LogError(message);
        }
        public void Error(string message, params object[] args)
        {
            _logger?.LogError(message, args);
        }

        public void Error(Exception exception)
        {
            _logger?.LogError(exception, exception.Message);
        }

        public void Error(Exception exception, string message, params object[] args)
        {
            _logger?.LogError(exception, message, args);
        }

        public void Info(string message)
        {
            _logger?.LogInformation(message);
        }

        public void Info(dynamic dataBaseLogInfo, LogLevel level, string message = null, string messageTemplate = "")
        {
            throw new NotImplementedException();
        }


        public void Info(string message, params object[] args)
        {
            _logger?.LogInformation(message, args);
        }

        

        public void Warning(string message, Exception exception)
        {
            _logger?.LogWarning(exception, message);
        }

        public void Warning(string message)
        {
            _logger?.LogWarning(message);
        }

        public void Warning(Exception exception)
        {
            _logger?.LogWarning(exception, exception.Message);
        }
    }
}