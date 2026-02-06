using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface IGeneralDataBaseTarget : IDataBaseTarget
    {
        void Change(Action<IDataBaseTarget> changeExpression);
    }
}