using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.EntityModels;
using System.Net;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IResponseHelper
    {
        void SetFailedResponse(RequestContext httpContext, HttpStatusCode statusCode = HttpStatusCode.NotFound, string message = "Service is not simulated");
        Task SetOutPut(RequestContext httpContext, ModuleApi api);
        Task SetOutPut(RequestContext httpContext, CacheScenario service);
        Task SetOutPut(RequestContext httpContext, CacheCondition service);
        Task SetOutPut(RequestContext httpContext, Scenario service);
    }
}