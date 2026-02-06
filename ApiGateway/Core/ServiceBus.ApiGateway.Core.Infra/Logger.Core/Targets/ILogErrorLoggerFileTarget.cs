using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface ILogErrorLoggerFileTarget : IFileTarget
    {
        void Change(Action<IFileTarget> changeExpression);
    }
}