using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction
{
    public interface IEsbMiddleware
    {
        Task InvokeAsync(RequestContext context, EsbRequestDelegate next);
    }
}
