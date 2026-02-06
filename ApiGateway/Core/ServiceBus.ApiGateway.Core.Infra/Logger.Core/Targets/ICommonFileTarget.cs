using System;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets;

namespace ServiceBus.ApiGateway.Core.Business.Logger.Core.Targets
{
    public interface ICommonFileTarget : IFileTarget
    {
        void Change(Action<IFileTarget> changeExpression);
    }
}