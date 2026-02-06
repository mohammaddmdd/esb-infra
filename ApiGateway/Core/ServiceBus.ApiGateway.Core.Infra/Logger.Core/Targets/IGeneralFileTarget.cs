using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface IGeneralFileTarget : IFileTarget
    {
        void Change(Action<IFileTarget> changeExpression);
    }
}