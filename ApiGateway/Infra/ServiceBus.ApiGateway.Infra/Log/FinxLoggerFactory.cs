using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class FinxLoggerFactory : IFinxLoggerFactory
    {
        private readonly IFinxLogger _finxLogger;
        public FinxLoggerFactory(IFinxLogger finxLogger)
        {
            this._finxLogger = finxLogger;
        }
        public IFinxLogger GetErrorLogger()
        {
            return _finxLogger;
        }

        public IFinxLogger GetGeneralLogger()
        {
            return _finxLogger;
        }

        public IFinxLogger GetLogger(string loggerName)
        {
            return _finxLogger;
        }
    }
}
