using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.TemplateModels;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Simulator.Shared.Interfaces
{
    public interface ISahandHandler
    {
        Task<HandlerResult<string>> CreatePlainRequestBody(string KeyValue, SahandTemplate template, string privateKeyPem, ILogger logger);
        Task<HandlerResult<bool>> CheckAuthAndSign(Dictionary<string, string[]> headers, string sahandUsername, string sahandSharedSecret, string endPointUri, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api, ILogger logger);
    }
}
