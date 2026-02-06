using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Simulator.Shared.Models.ViewModels;
using Microsoft.AspNetCore.Http;

namespace Simulator.Shared.Interfaces
{
    public interface IAreaBusiness
    {
        Task<ApiResult<AreaModels.Index>> GetArea(long id, Role role, int areaId);
        Task<ApiResult<IEnumerable<AreaModels.Index>>> GetAreas(HttpRequest request);
        Task<ApiResult<IEnumerable<AreaModels.Index>>> GetAreaList(HttpRequest request);
        Task<ApiResult<bool>> UpSertArea(List<AreaModels.UpSert> Areas, string username, int areaId, Role role);
        Task<ApiResult<IEnumerable<AreaModels.Index>>> GetAreas(long id, Role role, int areaId);
    }
}
