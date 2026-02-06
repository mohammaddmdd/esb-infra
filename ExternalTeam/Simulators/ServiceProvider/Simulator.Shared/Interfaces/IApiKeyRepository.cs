using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IApiKeyRepository
    {
        Task<DbResult<ApiKey>> GetApiKey(long id, Role role, int areaId); 
        Task<DbResult<IEnumerable<ApiKey>>> GetApiKeys(Role role, int areaId);
        Task<DbResult<IEnumerable<ApiKey>>> GetApiKeysByAreaId(int areaId, Role role, int userAreaId);
        Task<DbResult<bool>> DeleteApiKey(long id, Role role, int areaId);
        Task<DbResult<bool>> UpSertApiKey(List<ApiKey> ApiKeys);
    }
}
