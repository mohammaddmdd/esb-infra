using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models;
using ServiceBus.Dashboard.Business.Services;
using ServiceBus.Dashboard.Core.Business;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Services;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands;

namespace ServiceBus.Dashboard.Api.Feature.Roles
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController : DashboardApiController
    {
        private readonly IRoleService _roleService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly ILogger<RolesController> _logger;
        private readonly DeploymentOption _deploymentOption;
        private readonly IAppSettingService appsettingService;
        private readonly IAccountService accountService;
        private readonly ConectionStringDecoderEncoderDecoder decoder;


        public RolesController(IHttpContextAccessor httpContextAccessor,
            IRoleService roleService,
            IMapper mapper,
            ILogger<RolesController> logger,
            IAppSettingService appsettingService,
            IAccountService accountService,
            ConectionStringDecoderEncoderDecoder decoder,
            DeploymentOption deploymentOption,
            ICurrentUser currentUser) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
        {
            _roleService = roleService;
            _mapper = mapper;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _deploymentOption = deploymentOption;
            this.appsettingService = appsettingService;
            this.accountService = accountService;
            this.decoder = decoder;
        }


        [ProducesResponseType(typeof(IEnumerable<RoleAccess>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IEnumerable<RoleAccess>> GetRoles()
        {
            int currentUserId = 0;
            int.TryParse(GetCurrentUserId(), out currentUserId);
            int? userId = currentUserId == 0 ? null : currentUserId;
            return await _roleService.GetRolesAsync(userId);
        }

        [ProducesResponseType(typeof(IEnumerable<RoleAccess>), StatusCodes.Status200OK)]
        [HttpGet("GetSuperAdminRoles")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IEnumerable<RoleAccess>> GetSuperAdminRoles()
        {
            var result = await appsettingService.GetSuperAdminAppSetting();
            var access = decoder.DecodeRaw(result?.FirstOrDefault(x => x.Key == ApiGateway.Core.Business.Constants.SuperAdminKeyAccess)?.Value, SuperAdmin.Encryptionkey);
            var users = decoder.DecodeRaw(result?.FirstOrDefault(x => x.Key == ApiGateway.Core.Business.Constants.SuperAdminKey)?.Value, SuperAdmin.Encryptionkey);
            return await _roleService.GetSuperAdminRoleAsync(access, users);
        }


        [ProducesResponseType(typeof(IEnumerable<RoleAccess>), StatusCodes.Status200OK)]
        [HttpGet("getUserAccesses")]
        [AllowAnonymous]
        public async Task<UserAccessCommand> GetUserAccessList()
        {
            var username = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);
            var isAccessToConfigOperation = _httpContextAccessor.HttpContext.User.FindFirstValue("IsAccessToConfigOperation");
            var Actions = _roleService.GetUserAccessList(username, out bool isAdmin, out bool isSuperAdmin);


            var ignoreIdsIfNotDeploymentUsers = new List<string>()
            { "GetModuleApiProps", "GetModuleApiPropMappings", "GetModuleApiDataMapping", "GetModuleApiDecisionMappings" };

            //if (_deploymentOption.UseDeployment && _deploymentOption.DeploymentAccessUsers.Any(m => m == username) && isAdmin)
            //{
            //    Actions.Add(new ActionInfo() { Id = "GetBranches", ControllerId = "Deployment", DisplayName = "Deployment-GetBranches" });
            //    Actions.Add(new ActionInfo() { Id = "GetKeysByPattern", ControllerId = "CacheTools", DisplayName = "CacheTools-GetKeysByPattern" });
            //    Actions.Add(new ActionInfo() { Id = "GetThrottles", ControllerId = "Throttle", DisplayName = "DeploymentGetThrottles" });
            //    Actions.Add(new ActionInfo() { Id = "AutoService", ControllerId = "AutoService", DisplayName = "Deployment-AutoService" });
            //}
            //else
            //{
            //    Actions = Actions.Where(a => a.ControllerId != "Deployment").ToList();
            //    Actions = Actions.Where(a => !ignoreIdsIfNotDeploymentUsers.Contains(a.Id)).ToList();
            //}

            //if (_deploymentOption.IsAccessContradiction && _deploymentOption.ContradictionAccessUsers.Any(m => m == username) && isAdmin)
            //    Actions.Add(new ActionInfo() { Id = "Contradiction", ControllerId = "Contradiction", DisplayName = "Contradiction" });

            Actions.Add(new ActionInfo() { Id = "AutoService", ControllerId = "AutoService", DisplayName = "Deployment-AutoService" });
            if (!_deploymentOption.UseDeployment || !_deploymentOption.DeploymentAccessUsers.Any(m => m == username) || !isAdmin)
            {
                Actions = Actions.Where(a => a.ControllerId != "Deployment").ToList();
                Actions = Actions.Where(a => a.ControllerId != "CacheTools").ToList();
                Actions = Actions.Where(a => a.ControllerId != "Throttle").ToList();
                Actions = Actions.Where(a => a.ControllerId != "ObjectStorage").ToList();
                Actions = Actions.Where(a => a.ControllerId != "AutoService").ToList();
                Actions = Actions.Where(a => !ignoreIdsIfNotDeploymentUsers.Contains(a.Id)).ToList();
            }

            if (!_deploymentOption.IsAccessContradiction || !_deploymentOption.ContradictionAccessUsers.Any(m => m == username) || !isAdmin)
            {
                Actions = Actions.Where(a => a.ControllerId != "Contradictions").ToList();
                Actions = Actions.Where(a => a.ControllerId != "TransactionsFailedToProcessOverQueue").ToList();

            }


            return new UserAccessCommand { IsAdmin = isSuperAdmin, Actions = Actions, IsAccessToConfigOperation = bool.Parse(isAccessToConfigOperation) };
        }

        [ProducesResponseType(typeof(IEnumerable<ControllerInfo>), StatusCodes.Status200OK)]
        [HttpGet("getControllers")]
        public async Task<IEnumerable<ControllerInfo>> GetControllers()
        {
            return await _roleService.GetControllersAsync();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task AddRole([FromBody] CreateRoleCommand model)
        {
			int currentUserId = 0;
			int.TryParse(GetCurrentUserId(), out currentUserId);
			int? userId = currentUserId == 0 ? null : currentUserId;
			if (!userId.HasValue)
				throw new System.Exception(@$"UserId not found.");

			await _roleService.AddRoleAsync(model.Name, model.Description, model.Controllers, model.Actions, userId.Value);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task UpdateRole([FromBody] UpdateUserRoleCommand model)
        {
            //Add mapping
            if (model.Id == "0")
            {
                if (string.IsNullOrEmpty(model.Description))
                    throw new System.Exception("Users are empty");

                var userList = model.Description.Replace(" ", "").Split(',');
                var userAccountList = (await accountService.GetAccoutsAsync(null)).Select(x => x.UserName);

                var notfoundUser = userList.FirstOrDefault(x => !userAccountList.Contains(x));
                if (!string.IsNullOrEmpty(notfoundUser))
                    throw new System.Exception(@$"User {notfoundUser} not found.");

                var users = decoder.EncodePassword(model.Description, SuperAdmin.Encryptionkey);
                var access = await _roleService.GetAccessString(model.Controllers, model.Actions);
                access = decoder.EncodePassword(access, SuperAdmin.Encryptionkey);
                await appsettingService.UpdateSuperAdminAppSetting(access, users);
            }
            else
                await _roleService.UpdateRoleAsync(model.Id, model.Name, model.Description, model.Controllers, model.Actions);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{roleId}")]
        public async Task DeleteRole([FromRoute] int roleId)
        {
            await _roleService.DeleteRoleAsync(roleId);
        }

        [HttpPost("addclaims")]
        public async Task AddClaims([FromBody] CreateRoleClaimCommand createRoleClaimCommand)
        {
            await _roleService.AddClaimesToRole(createRoleClaimCommand.RoleName, createRoleClaimCommand.Claims);
        }

        [HttpGet("{roleId}/users")]
        public async Task<List<UserDTO>> RoleUsers([FromRoute] int roleId)
        {
            var roleUsers = await _roleService.GetRoleUsers(roleId);

            return roleUsers.Select(m => new UserDTO
            {
                Id = m.Id,
                Email = m.Email,
                Enable = m.Enable,
                IsAccessToConfigOperation = m.IsAccessToConfigOperation,
                IsAdmin = m.IsAdmin,
                JoinDate = m.JoinDate,
                UserName = m.UserName,
            }).ToList();
        }
    }
}