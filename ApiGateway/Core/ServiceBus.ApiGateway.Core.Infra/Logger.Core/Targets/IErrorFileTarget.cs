using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface IErrorFileTarget : IFileTarget
    {
        void Change(Action<IFileTarget> changeExpression);
    }
}