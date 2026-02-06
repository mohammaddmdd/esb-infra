using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IAuthenticationHandler
    {
        Task<HandlerResult<bool>> AuthenticateAsync(Dictionary<string, string[]> requestHeaders, string sharedSecret, ILogger logger);
        Task<HandlerResult<bool>> BasicAuthenticateAsync(Dictionary<string, string[]> requestHeaders, string username, string password, ILogger logger);
        Task<HandlerResult<bool>> SahandBasicAuthenticateAsync(Dictionary<string, string[]> requestHeaders, string username, string password, ILogger logger);
    }
}