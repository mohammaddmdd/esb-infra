using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Business.Services;
using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly IAccountExceptionFactory _exceptionFactory;
        private readonly IAccountService accountService;
        private readonly SuperAdmin _superAdmin;
        private readonly IControllerDiscoveryService _controllerDiscovery;
        private readonly ILogger<RoleService> _logger;

        public RoleService(RoleManager<Role> roleManager,
            UserManager<User> userManager,
            IControllerDiscoveryService controllerDiscovery,
            IAccountExceptionFactory exceptionFactory,
            IAccountService accountService,
            SuperAdmin superAdmin,
            ILogger<RoleService> logger)
        {
            _roleManager = roleManager;
            _roleManager = roleManager;
            _controllerDiscovery = controllerDiscovery;
            _exceptionFactory = exceptionFactory;
            this.accountService = accountService;
            _userManager = userManager;
            _superAdmin = superAdmin;
            _logger = logger;
        }

        public async Task<List<RoleAccess>> GetRolesAsync(int? userId)
        {
            _logger.LogInformation($"{nameof(GetRolesAsync)} started - UserId: {userId}");

            try
            {
                var roles = _roleManager.Roles.ToList();

                if (roles != null && roles.Any())
                    _logger.LogInformation($"Roles fetched successfully . fetched items : {roles.Count}");
                else
                    _logger.LogInformation($"0 Roles was fetched .");

                if (userId.HasValue)
                {
                    int? hirUserId = userId;
                    int level = 0;

                    while (hirUserId.HasValue)
                    {
                        var huser = await _userManager.FindByIdAsync(hirUserId.Value.ToString());
                        if (huser != null)
                        {
                            hirUserId = huser.ParentUserId;
                            level++;
                        }
                        else
                        {
                            hirUserId = null;
                            level = 99999;
                        }
                    }

                    var user = await _userManager.FindByIdAsync(userId.ToString());
                    if (user != null)
                        _logger.LogInformation($"User Fetched successfully . user : {user.ToSafeJson()}");

                    var features = await accountService.GetFeatures();
                    if (!features.Users.Any(m => m.ToLower() == user.UserName.ToLower()))
                    {
                        var userRoles = await _userManager.GetRolesAsync(user);
                        foreach (var item in roles.ToList())
                        {
                            if (!userRoles.Any(m => m.ToLower() == item.Name.ToLower()))
                                roles.Remove(item);
                        }

                        var levelRoles = await _roleManager.Roles.ToListAsync();
                        foreach (var item in levelRoles)
                        {
                            if (int.TryParse(item.Access, out int lvl) && lvl >= level && !roles.Any(m => m.NormalizedName == item.NormalizedName))
                                roles.Add(item);
                        }
                    }
                }

                List<RoleAccess> roleAccess = new List<RoleAccess>();
                foreach (var role in roles)
                {
                    //var controllers = !string.IsNullOrEmpty(role.Access) ? JsonConvert.DeserializeObject<List<ControllerInfo>>(role.Access) : new List<ControllerInfo>();
                    //if (!_superAdmin.IsSuperAdmin)
                    //	controllers = controllers.Where(x => _superAdmin.ControllerIds.Contains(x.Id)).ToList();
                    //var ControllerWithAllActions = controllers.Count > 0 ? GetControllersAsync().Result.Where(x => controllers.Select(c => c.Id).Contains(x.Id)).ToList() : new List<ControllerInfo>();
                    //var actions = controllers.SelectMany(x => x.Actions) != null ? controllers.SelectMany(x => x.Actions).ToList() : new List<ActionInfo>();
                    //if (!_superAdmin.IsSuperAdmin)
                    //	actions = actions.Where(x => _superAdmin.ActionIds.Contains(x.Id)).ToList();

                    var roleClaims = await _roleManager.GetClaimsAsync(role);
                    var accessList = roleClaims?.Select(m => m.Type).ToList();

                    roleAccess.Add(new RoleAccess
                    {
                        Actions = default,
                        Controllers = default,
                        Description = role.Description,
                        Id = role.Id,
                        Name = role.Name,
                        RoleAccessList = accessList
                    });
                }

                if (roleAccess != null && roleAccess.Any())
                    _logger.LogInformation($"{nameof(GetRolesAsync)} completed successfully - UserId: {userId}, RolesCount: {roleAccess.Count}");
                else
                    _logger.LogInformation($"{nameof(GetRolesAsync)} finished successfully without any fetched data - UserId: {userId}");


                return roleAccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetRolesAsync)} failed - UserId: {userId}");
                throw;
            }
        }

        public async Task<List<RoleAccess>> GetSuperAdminRoleAsync(string access, string users)
        {
            _logger.LogInformation($"{nameof(GetSuperAdminRoleAsync)} started - Access: {access}, Users: {users}");

            try
            {
                var role = new Role();

                //role.Access = access;

                List<RoleAccess> roleAccess = new List<RoleAccess>();
                //var controllers = !string.IsNullOrEmpty(role.Access) ? JsonConvert.DeserializeObject<List<ControllerInfo>>(role.Access) : new List<ControllerInfo>();
                //var ControllerWithAllActions = controllers.Count > 0 ? GetControllersAsync().Result.Where(x => controllers.Select(c => c.Id).Contains(x.Id)).ToList() : new List<ControllerInfo>();
                //var actions = controllers.SelectMany(x => x.Actions) != null ? controllers.SelectMany(x => x.Actions).ToList() : new List<ActionInfo>();

                roleAccess.Add(new RoleAccess
                {
                    //Actions = actions,
                    //Controllers = ControllerWithAllActions,
                    Description = users,
                    Id = role.Id,
                    Name = role.Name
                });

                _logger.LogInformation($"{nameof(GetSuperAdminRoleAsync)} completed successfully - RoleAccessCount: {roleAccess.Count}");
                return roleAccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetSuperAdminRoleAsync)} failed - Access: {access}, Users: {users}");
                throw;
            }
        }

        public List<ActionInfo> GetUserAccessList(string username, out bool isAdmin, out bool isSuperAdmin)
        {
            _logger.LogInformation($"{nameof(GetUserAccessList)} started - UserName: {username}");

            try
            {
                List<ActionInfo> actions = new List<ActionInfo>();

			    isAdmin = _userManager.Users.FirstOrDefault(x => x.UserName == username).IsAdmin;

                if (isAdmin)
                    _logger.LogInformation($"Admin fetched successfully . username : {username} ");

                //if (!_superAdmin.IsSuperAdmin)
                //{
                //	if (!isAdmin)
                //	{
                //		var userAccesses = _userManager.Users.Where(x => x.UserName == username).SelectMany(x => x.UserRoles.Join(_roleManager.Roles, u => u.RoleId, r => r.Id, (u, r) => r.Access)).ToList();

                //		foreach (var userAccess in userAccesses)
                //		{
                //			if (!string.IsNullOrEmpty(userAccess))
                //			{
                //				var action = JsonConvert.DeserializeObject<List<ControllerInfo>>(userAccess);
                //				actions.AddRange(action.SelectMany(x => x.Actions).Where(x => _superAdmin.ActionIds.Contains(x.Id)));
                //			}
                //		}
                //	}
                //	else
                //	{
                //		actions = GetActionsAsync(GetControllersAsync().Result.Select(x => x.Id).ToList()).Result;
                //	}
                //}
                isAdmin = isAdmin || _superAdmin.IsSuperAdmin;
                isSuperAdmin = _superAdmin.IsSuperAdmin;

                _logger.LogInformation($"{nameof(GetUserAccessList)} completed successfully - UserName: {username}, IsAdmin: {isAdmin}, IsSuperAdmin: {isSuperAdmin}, ActionsCount: {actions.Count}");
                return actions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetUserAccessList)} failed - UserName: {username}");
                isAdmin = false;
                isSuperAdmin = false;
                throw;
            }
        }

        public async Task AddRoleAsync(string name, string description, List<ControllerInfo> controllerInfos, List<ActionInfo> actionInfos, int userId)
        {
            _logger.LogInformation($"{nameof(AddRoleAsync)} started . controllerInfos: {controllerInfos?.ToSafeJson()}, actionInfos : {actionInfos?.ToSafeJson()} , description : {description} , name : {name} ,  UserId: {userId}");

            try
            {
                int? hirUserId = userId;
                int level = 0;

                while (hirUserId.HasValue)
                {
                    var huser = await _userManager.FindByIdAsync(hirUserId.Value.ToString());
                    if (huser != null)
                    {
                        hirUserId = huser.ParentUserId;
                        level++;

                        _logger.LogInformation($"User found . user : {huser.ToSafeJson()}");
                    }
                    else
                    {
                        _logger.LogWarning($"{nameof(AddRoleAsync)} - Parent User not found - Level: {level}, UserId: {userId}");
                        throw new System.Exception(@$"Parent User not found level: {level}.");
                    }
                }

                //string controllers = "";
                //List<ControllerInfo> accessList = new List<ControllerInfo>();
                //if (controllerInfos != null && controllerInfos.Any())
                //{
                //	foreach (var controller in controllerInfos)
                //	{

                //		if (actionInfos != null && actionInfos.Any())
                //		{
                //			var selectedActions = actionInfos.Where(x => x.ControllerId == controller.Id).ToList();
                //			if (selectedActions.Count > 0)
                //			{
                //				var selectedActionFromControllers = controller.Actions.Where(x => actionInfos.Select(a => a.Id).Contains(x.Id)).ToList();
                //				controller.Actions = selectedActionFromControllers;

                //				accessList.Add(controller);
                //			}
                //			else
                //				accessList.Add(controller);
                //		}
                //		else
                //			accessList.Add(controller);
                //	}

                //	controllers = JsonConvert.SerializeObject(accessList);
                //}

                var role = new Role { Name = name, Description = description, Access = level.ToString() };
                await _roleManager.CreateAsync(role);

                _logger.LogInformation($"{nameof(AddRoleAsync)} completed successfully - RoleId: {role.Id}, Name: {name}, Level: {level}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddRoleAsync)} failed - Name: {name}, UserId: {userId}");
                throw;
            }
        }
        public async Task UpdateRoleAsync(string id, string name, string description, List<ControllerInfo> controllerInfos, List<ActionInfo> actionInfos)
        {
            _logger.LogInformation($"{nameof(UpdateRoleAsync)} started - RoleId: {id}, Name: {name} , actionInfos : {actionInfos?.ToSafeJson()} , controllerInfos : {controllerInfos?.ToSafeJson()}");

            try
            {
                var role = (Role)await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    _logger.LogWarning($"{nameof(UpdateRoleAsync)} - Role not found - RoleId: {id}");
                    _exceptionFactory.RoleNotFound(id);
                }

                _logger.LogInformation($"Original before update properties - Role : {role.ToSafeJson()}");

                //string controllers = "";
                //List<ControllerInfo> accessList = new List<ControllerInfo>();
                //if (controllerInfos != null && controllerInfos.Any())
                //{
                //	foreach (var controller in controllerInfos)
                //	{

                //		if (actionInfos != null && actionInfos.Any())
                //		{
                //			var selectedActions = actionInfos.Where(x => x.ControllerId == controller.Id).ToList();
                //			if (selectedActions.Count > 0)
                //			{
                //				var selectedActionFromControllers = controller.Actions.Where(x => actionInfos.Select(a => a.Id).Contains(x.Id)).ToList();
                //				controller.Actions = selectedActionFromControllers;

                //				accessList.Add(controller);
                //			}
                //			else
                //			{
                //				var controllerWithAllActions = GetControllersAsync().Result.FirstOrDefault(x => x.Id == controller.Id);
                //				accessList.Add(controllerWithAllActions);
                //			}
                //		}
                //		else
                //			accessList.Add(controller);
                //	}

                //	controllers = JsonConvert.SerializeObject(accessList);
                //}
                role.Name = name;
                role.Description = description;
                //role.Access = controllers;
                await _roleManager.UpdateAsync(role);

                _logger.LogInformation($"{nameof(UpdateRoleAsync)} completed successfully - RoleId: {role.Id}, Name: {name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(UpdateRoleAsync)} failed - RoleId: {id}, Name: {name}");
                throw;
            }
        }

        public Task<string> GetAccessString(List<ControllerInfo> controllerInfos, List<ActionInfo> actionInfos)
        {
            _logger.LogInformation($"{nameof(GetAccessString)} started - Controllers: {controllerInfos?.ToSafeJson()}, Actions: {actionInfos?.ToSafeJson()}");

            try
            {
                string controllers = "";
                List<ControllerInfo> accessList = new List<ControllerInfo>();
                if (controllerInfos != null && controllerInfos.Any())
                {
                    foreach (var controller in controllerInfos)
                    {

                        if (actionInfos != null && actionInfos.Any())
                        {
                            var selectedActions = actionInfos.Where(x => x.ControllerId == controller.Id).ToList();
                            if (selectedActions.Count > 0)
                            {
                                var selectedActionFromControllers = controller.Actions.Where(x => actionInfos.Select(a => a.Id).Contains(x.Id)).ToList();
                                controller.Actions = selectedActionFromControllers;

                                accessList.Add(controller);
                            }
                            else
                            {
                                var controllerWithAllActions = GetControllersAsync().Result.FirstOrDefault(x => x.Id == controller.Id);
                                accessList.Add(controllerWithAllActions);
                            }
                        }
                        else
                            accessList.Add(controller);
                    }

                    controllers = JsonConvert.SerializeObject(accessList);
                }

                _logger.LogInformation($"{nameof(GetAccessString)} completed successfully - AccessListCount: {accessList?.Count}");
                return Task.FromResult(controllers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetAccessString)} failed");
                throw;
            }
        }

        public async Task DeleteRoleAsync(int id)
        {
            _logger.LogInformation($"{nameof(DeleteRoleAsync)} started - RoleId: {id}");

            try
            {
                var role = await _roleManager.FindByIdAsync(id.ToString());
                if (role == null)
                {
                    _logger.LogWarning($"{nameof(DeleteRoleAsync)} - Role not found - RoleId: {id}");
                    _exceptionFactory.RoleNotFound(id.ToString());
                }

                _logger.LogInformation($"{nameof(DeleteRoleAsync)} - Role found, attempting to delete - Role : {role.ToSafeJson()}");

                await _roleManager.DeleteAsync(role);

                _logger.LogInformation($"{nameof(DeleteRoleAsync)} completed successfully - RoleId: {id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(DeleteRoleAsync)} failed - RoleId: {id}");
                throw;
            }
        }

        public Task<bool> HasAccessToActionAsync(string actionId, int[] roles)
        {
            _logger.LogInformation($"{nameof(HasAccessToActionAsync)} started - ActionId: {actionId}, Roles: {roles?.ToSafeJson()}");

            try
            {
                _logger.LogInformation($"{nameof(HasAccessToActionAsync)} completed successfully - ActionId: {actionId}, Result: false");
                return Task.FromResult(false);

                //if (roles == null || !roles.Any())
                //	return Task.FromResult(false);

                //var roleList = _roleManager.Roles.Where(x => roles.Contains(x.Id)).AsQueryable();
                //var accessList = roleList.Select(r => r.Access).ToList();
                //if (accessList == null)
                //	return Task.FromResult(false);
                //else
                //{
                //	List<ControllerInfo> accesses = new List<ControllerInfo>();
                //	foreach (var access in accessList)
                //	{
                //		if (string.IsNullOrEmpty(access))
                //			continue;

                //		var controllerInfoList = JsonConvert.DeserializeObject<List<ControllerInfo>>(access);
                //		accesses.AddRange(controllerInfoList);
                //	}
                //	if (accesses.Count == 0)
                //		return Task.FromResult(false);
                //	else
                //		return Task.FromResult(accesses.SelectMany(x => x.Actions).Any(x => x.Id == actionId));
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(HasAccessToActionAsync)} failed - ActionId: {actionId}");
                throw;
            }
        }

        public async Task<List<ControllerInfo>> GetControllersAsync()
        {
            _logger.LogInformation($"{nameof(GetControllersAsync)} started .");

            try
            {
                if (_superAdmin.IsSuperAdmin)
				    return await Task.FromResult(_controllerDiscovery.GetControllers().ToList());
                else
                {
                    var result = await Task.FromResult(_controllerDiscovery.GetControllers().ToList());
				    return result.Where(x => _superAdmin.ControllerIds.Contains(x.Id)).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetControllersAsync)} failed");
                throw;
            }
        }

        public async Task<List<ActionInfo>> GetActionsAsync(List<string> controllerIds)
        {
                if (_superAdmin.IsSuperAdmin)
				    return await Task.FromResult(_controllerDiscovery.GetActions(controllerIds).ToList());
                else
                {
				    var result = await Task.FromResult(_controllerDiscovery.GetActions(controllerIds).ToList());
				    return result.Where(x => _superAdmin.ActionIds.Contains(x.Id)).ToList();
                }
        }

        public async Task AddClaimesToRole(string roleName, List<string> claims)
        {
            _logger.LogInformation($"{nameof(AddClaimesToRole)} started - RoleName: {roleName}, Claims: {claims?.ToSafeJson()}");

            try
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null)
                {
                    _logger.LogWarning($"{nameof(AddClaimesToRole)} - Role not found - RoleName: {roleName}");
                    _exceptionFactory.RoleNotFound(roleName);
                }

                _logger.LogInformation($"Role found . role : {role.ToSafeJson()}");

                var roleClaims = await _roleManager.GetClaimsAsync(role);
                foreach (var claim in roleClaims)
                {
                    if (!claims.Any(m => m == claim.Type))
                        await _roleManager.RemoveClaimAsync(role, claim);
                }

                roleClaims = await _roleManager.GetClaimsAsync(role);
                foreach (var item in claims)
                {
                    if (roleClaims != null && roleClaims.Any(m => m.Type == item)) continue;

                    await _roleManager.AddClaimAsync(role, new System.Security.Claims.Claim(item, "true"));
                }

                _logger.LogInformation($"{nameof(AddClaimesToRole)} completed successfully - RoleName: {roleName}, ClaimsCount: {claims?.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddClaimesToRole)} failed - RoleName: {roleName}");
                throw;
            }
        }

        public async Task<List<User>> GetRoleUsers(int roleId)
        {
            _logger.LogInformation($"{nameof(GetRoleUsers)} started - RoleId: {roleId}");

            try
            {
                var role = await _roleManager.FindByIdAsync(roleId.ToString());
                if (role == null)
                {
                    _logger.LogWarning($"{nameof(GetRoleUsers)} - Role not found - RoleId: {roleId}");
                    _exceptionFactory.RoleNotFound(roleId.ToString());
                }

                _logger.LogInformation($"role found . role : {role.ToSafeJson()}");

                var users = await _userManager.GetUsersInRoleAsync(role.Name);
                if (users == null)
                {
                    _logger.LogInformation($"{nameof(GetRoleUsers)} completed successfully - RoleId: {roleId}, UsersCount: 0");
                    return new List<User>();
                }

                _logger.LogDebug($"{nameof(GetRoleUsers)} completed successfully - RoleId: {roleId}, Users: {users?.ToSafeJson()}");
                return users.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetRoleUsers)} failed - RoleId: {roleId}");
                throw;
            }
        }
    }
}
