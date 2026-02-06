namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers
{
    public interface IFinxLoggerFactory
    {
        IFinxLogger GetLogger(string loggerName);

        IFinxLogger GetGeneralLogger();
        IFinxLogger GetErrorLogger();
    }
}