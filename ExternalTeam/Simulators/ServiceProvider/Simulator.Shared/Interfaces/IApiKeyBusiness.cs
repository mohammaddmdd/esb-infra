using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models.ViewModels;

namespace Simulator.Shared.Interfaces
{
    public interface IApiKeyBusiness
    {
        Task<ApiResult<ApiKeyModels.Index>> GetApiKey(long id, Role role, int ApiKeyId);
        Task<ApiResult<IEnumerable<ApiKeyModels.Index>>> GetApiKeys(HttpRequest request);
        Task<ApiResult<bool>> UpSertApiKey(List<ApiKeyModels.UpSert> ApiKeys);
        Task<ApiResult<IEnumerable<ApiKeyModels.Index>>> GetApiKeys(long id, Role role, int ApiKeyId);
        Task<ApiResult<bool>> DeleteApiKey(long id, HttpRequest request);
        Task<ApiResult<IEnumerable<ApiKeyModels.Index>>> GetApiKeysByAreaId(int areaId, HttpRequest request);
    }
}
