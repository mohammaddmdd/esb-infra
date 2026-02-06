using Simulator.Shared.Enums;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using System.Collections.Generic;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.Shared.Interfaces
{
    public interface IAreaRepository
    {
        Task<DbResult<Area>> GetArea(long id, Role role, int areaId);
        Task<DbResult<bool>> UpSertArea(List<Area> Areas, long userId, int areaId, Role role);
        Task<DbResult<IEnumerable<Area>>> GetAreas(Role role);
        Task<DbResult<IEnumerable<Area>>> GetAreas(long id, Role role, int areaId);
        Task<DbResult<IEnumerable<Area>>> GetAreaList(Role role, int areaId);
        Task<DbResult<List<int>>> GetGeneralAreaIds(List<string> generalAreas);
        Task<DbResult<int>> GetAreaIdFromApiKey(string apiKey);
    }
}