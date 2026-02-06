

using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Models;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.LayoutRenderers
{
    public interface ILayoutRenderer
    {
        object Append(LayoutRendererLogInfo layoutRendererLogInfo);
        string Name { get; }
    }
}
