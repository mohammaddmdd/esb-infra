using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.TemplateModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IHarimHandler
    {
        Task<HandlerResult<string>> CreatePlainRequestBodyV2(string KeyValue, HarimTemplate harimTemplate, string privateKeyPem, ILogger logger);
        Task<HandlerResult<string>> CreatePlainRequestBodyV1(string KeyValue, HarimTemplate harimTemplate, string privateKeyPem, ILogger logger);
        Task<HandlerResult<bool>> CheckHarimAuthAndSign(Dictionary<string, string[]> headers, string sharedSecret, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api, ILogger logger);
    }
}