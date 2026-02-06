using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models.ContextModels;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IRequestHelper
    {
        string ExtractQueryString(RequestContext httpContext);
        Task<string> ExtractRequestBody(RequestContext httpContext);
        string ExtractSoapAction(RequestContext httpContext, string body);
    }
}