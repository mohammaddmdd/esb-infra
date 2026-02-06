using System.Threading.Tasks;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.PostmanModels;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.Shared.Interfaces
{
    public interface IModuleApiBusiness
    {
        Task<ApiResult<ModuleApiModels.Index>> GetModuleApi(long id);
        Task<ApiResult<IEnumerable<ModuleApiModels.Index>>> GetModuleApis(HttpRequest request);
        //Task<ApiResult<IEnumerable<string>>> GetModuleApiNames(HttpRequest request);
        Task<ApiResult<IEnumerable<ModuleApiData>>> GetModuleApiNames(HttpRequest request);
        Task<ApiResult<bool>> DeleteModuleApi(long id, HttpRequest request);
        Task<ApiResult<ModuleApiModels.Index>> GetModuleApi(long id, HttpRequest request);
        Task<ApiResult<bool>> UpSertModuleApi(List<ModuleApiModels.UpSert> moduleApis, HttpRequest request);
        Task<ApiResult<IEnumerable<ModuleApiWithRoleModels.Index>>> GetModuleApisByModuleId(long moduleId, HttpRequest request);
        Task<ApiResult<Postman>> GetPostman(long moduleApiId, HttpRequest request);
        Task<ApiResult<TemplateViewModels.Index>> GetTemplate(long moduleApiId, HttpRequest request);
        Task<ApiResult<bool>> ImportAsync(string fileString, HttpRequest request);
        Task<ApiResult<IEnumerable<ModuleApi>>> ExportAsync(long moduleId);
    }
}