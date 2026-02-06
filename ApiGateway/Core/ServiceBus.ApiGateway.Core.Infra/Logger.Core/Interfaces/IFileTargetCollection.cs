using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Interfaces
{
    public interface IFileTargetCollection : IList<IFileTarget>
    {
        IGeneralFileTarget GeneralFileTarget { get; }
        IErrorFileTarget ErrorFileTarget { get; }
        ILogErrorLoggerFileTarget LogErrorLoggerFileTarget { get; }

        IFileTarget GetLogger(string name);
    }
}
