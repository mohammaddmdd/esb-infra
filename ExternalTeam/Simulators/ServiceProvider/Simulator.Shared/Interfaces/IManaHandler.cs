using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.TemplateModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IManaHandler
    {
        Task<HandlerResult<string>> CreatePlainRequestBody(string KeyValue, ManaTemplate template, string privateKeyPem, ILogger logger);
        Task<HandlerResult<bool>> CheckManaAuthAndSign(Dictionary<string, string[]> headers, string manaUsername, string manaPassword, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api, ILogger logger);
    }
}
