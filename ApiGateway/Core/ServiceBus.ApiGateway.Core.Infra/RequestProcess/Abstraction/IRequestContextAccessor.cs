using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction
{
    public interface IRequestContextAccessor
    {
        RequestContext RequestContext { get; set; }
    }
}
