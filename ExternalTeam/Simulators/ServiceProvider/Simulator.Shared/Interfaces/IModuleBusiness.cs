using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Simulator.Shared.Interfaces
{
    public interface IModuleBusiness
    {
        Task<ApiResult<ModuleModels.Index>> GetModule(long id);
        Task<ApiResult<ModuleModels.Index>> GetModule(long id, HttpRequest request);
        Task<ApiResult<IEnumerable<ModuleModels.Index>>> GetModules();
        Task<ApiResult<bool>> DeleteModule(long id, HttpRequest request);
        Task<ApiResult<bool>> UpSertModule(List<ModuleModels.UpSert> modules, HttpRequest request);
        //Task<ApiResult<IEnumerable<ModuleModels.Index>>> GetModules(long id, HttpRequest request);
        Task<ApiResult<IEnumerable<ModuleWithRoleModels.Index>>> GetModules(HttpRequest request);
        Task<ApiResult<IEnumerable<ModuleModels.Index>>> GetModulesByUserId(long userId);
        Task<ApiResult<bool>> SimulateESB(string path, HttpRequest request);
        Task<ApiResult<bool>> InquirySimulateEsb(string path, HttpRequest request);
        Task<ApiResult<bool>> InquirySimulateThirdParty(string path, HttpRequest request);
        Task<ApiResult<bool>> SimulateThirdParty(string path, HttpRequest request);
    }
}