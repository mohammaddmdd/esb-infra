using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public class TargetRule
    {
        public TargetRule(string loggerNamePattern)
            : this(loggerNamePattern, LogLevel.Info, LogLevel.Error)
        {

        }

        public TargetRule(string loggerNamePattern, LogLevel logLevel)
            : this(loggerNamePattern, logLevel, logLevel)
        {

        }

        public TargetRule(string loggerNamePattern, LogLevel minLogLevel, LogLevel maxLogLevel)
        {
            LoggerNamePattern = loggerNamePattern;
            MinLogLevel = minLogLevel;
            MaxLogLevel = maxLogLevel;
        }

        public string LoggerNamePattern { get; }
        public LogLevel MinLogLevel { get; set; } = LogLevel.Info;
        public LogLevel MaxLogLevel { get; set; } = LogLevel.Error;
    }
}