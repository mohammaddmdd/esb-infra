using System.Threading.Tasks;
using Simulator.Shared.Models;
using System.Collections.Generic;
using Simulator.Shared.Models.ViewModels;
using static Simulator.Shared.Models.ViewModels.UserModels;
using Microsoft.AspNetCore.Http;

namespace Simulator.Shared.Interfaces
{
    public interface IUserBusiness
    {
        Task<AuthenticatedResponse> ValidateUser(Login login);
        Task<ApiResult<bool>> DeleteUser(long id, HttpRequest request);
        Task<ApiResult<SingleBase>> GetUser(HttpRequest request);
        Task<ApiResult<IEnumerable<VmIndex>>> GetUsers(HttpRequest request);
        Task<ApiResult<bool>> InsertUpdate(VmIndex user, HttpRequest request);
        Task<ApiResult<bool>> ChangePassword(UserPassword userPassword, HttpRequest request);
    }
}
