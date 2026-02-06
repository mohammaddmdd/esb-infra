namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers
{
    public interface IFinxLogger
    {
        void Error(string message);
        void Error(string message, System.Exception exception);
        void Error(System.Exception exception, string message, params object[] args);
        void Error(System.Exception exception);
        void Error(string message, params object[] args);
        void Warning(string message, System.Exception exception);
        void Warning(string message);
        void Warning(System.Exception exception);
        void Info(string message);
        void Info(dynamic dataBaseLogInfo, LogLevel level, string message = null, string messageTemplate = "");
        void Info(string message, params object[] args);
    }
}