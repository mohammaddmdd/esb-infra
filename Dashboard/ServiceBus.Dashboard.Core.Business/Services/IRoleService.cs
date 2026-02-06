using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ServiceBus.Dashboard.Core.Business.Services
{
    public interface IRoleService
    {
        Task<List<RoleAccess>> GetRolesAsync(int? userId);
        List<ActionInfo> GetUserAccessList(string userName,out bool isAdmin, out bool isSuperAdmin);
        Task<List<ControllerInfo>> GetControllersAsync();
        Task<List<ActionInfo>> GetActionsAsync(List<string> controllerIds);
        Task AddRoleAsync(string name, string description, List<ControllerInfo> controllerInfos,List<ActionInfo> actionInfos, int userId);
        Task DeleteRoleAsync(int id);
        Task UpdateRoleAsync(string id, string name, string description, List<ControllerInfo> controllerInfos, List<ActionInfo> actionInfos);
        Task<bool> HasAccessToActionAsync(string actionId, int[] roles);

        Task AddClaimesToRole(string roleName, List<string> claims);
        Task<List<User>> GetRoleUsers(int roleId);

        Task<List<RoleAccess>> GetSuperAdminRoleAsync(string access, string users);
        Task<string> GetAccessString(List<ControllerInfo> controllers, List<ActionInfo> actions);
    }
}
