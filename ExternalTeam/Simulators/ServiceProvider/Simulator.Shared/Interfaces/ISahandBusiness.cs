using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.Options;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface ISahandBusiness
    {
        Task<ApiResult<SahandSignEncResult>> GenerateIssuerData(SahandRequest request, SahandToolOptions tooloptions, ILogger logger);
    }
}