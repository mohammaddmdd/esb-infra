using System;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets;

namespace ServiceBus.ApiGateway.Core.Business.Logger.Core.Targets
{
    public interface ICommonDataBaseTarget : IDataBaseTarget
    {
        void Change(Action<IDataBaseTarget> changeExpression);
    }
}