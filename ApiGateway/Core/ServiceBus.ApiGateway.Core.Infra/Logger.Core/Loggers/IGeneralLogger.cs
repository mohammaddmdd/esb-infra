namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers
{
    public interface IGeneralLogger
    {
        void Error(string message, params object[] args);
        void Error(System.Exception exception);
        void Info(string message, params object[] args);
        void LogInDataBase(object dataBaseLogInfo);
    }
}