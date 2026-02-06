using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface IResponseTimeDataBaseTarget : IDataBaseTarget
    {
        void Change(Action<IDataBaseTarget> changeExpression);
    }
}
