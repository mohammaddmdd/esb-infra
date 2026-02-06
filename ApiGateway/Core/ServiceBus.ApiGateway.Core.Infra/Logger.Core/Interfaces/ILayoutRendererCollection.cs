using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.LayoutRenderers;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Interfaces
{
    public interface ILayoutRendererCollection : IList<ILayoutRenderer>
    {
    }
}