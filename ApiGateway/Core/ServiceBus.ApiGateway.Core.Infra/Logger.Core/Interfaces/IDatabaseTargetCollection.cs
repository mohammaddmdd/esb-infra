using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Interfaces
{
    public interface IDatabaseTargetCollection : IList<IDataBaseTarget>
    {
        IResponseTimeDataBaseTarget ResponseTimeDataBaseTarget { get; }
        IGeneralDataBaseTarget GeneralDataBaseTarget { get; }
        IDataBaseTarget GetLogger(string name);
    }
}
