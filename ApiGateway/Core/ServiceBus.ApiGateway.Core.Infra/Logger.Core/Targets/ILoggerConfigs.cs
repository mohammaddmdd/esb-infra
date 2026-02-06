using System;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Configs;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface ILoggerCollectionConfigs
    {
        IFileTargetCollection FileTargets { get; }
        IDatabaseTargetCollection DatabaseTargets { get; }
        ILayoutRendererCollection LayoutRenderers { get; }
        void Initialize(LoggerConfigsOptions options, Action<ILoggerCollectionConfigs> configLogger);
        void Dispose();
    }
}