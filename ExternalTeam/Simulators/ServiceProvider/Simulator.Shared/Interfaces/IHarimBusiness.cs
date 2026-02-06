using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.Options;
using System.Collections.Generic;
using Simulator.Shared.Enums;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IHarimBusiness
    {
        Task<ApiResult<HarimSignEncResult>> GenerateHarimIssuerData(HarimRequest harimRequest, HarimPostmanOptions options, HarimToolOptions tooloptions, ILogger logger);
    }
}