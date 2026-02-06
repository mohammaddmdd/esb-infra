using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Command;
using ServiceBus.Dashboard.Api.SharedModel.Security;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Services;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ServiceBus.ApiGateway.Core.Business.Constants;

namespace ServiceBus.Dashboard.Api.Feature.Account
{

	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class AccountsController : DashboardApiController
	{
		private readonly IAccountService _accountService;
		private readonly IMapper _mapper;
		private readonly ILogger<AccountsController> _logger;
		private readonly IDashboardCacheService cacheService;
		private readonly ICustomerService customerService;
		private readonly IAppSettingService appsettingService;
		private readonly ConectionStringDecoderEncoderDecoder decoder;

		public AccountsController(
			IAccountService accountService,
			IMapper mapper,
			IDashboardCacheService cacheService,
			ICustomerService customerService,
			IAppSettingService appsettingService,
			ConectionStringDecoderEncoderDecoder decoder,
			ILogger<AccountsController> logger,
			IHttpContextAccessor httpContextAccessor,
			IRoleService roleService,
			ICurrentUser currentUser,
			DeploymentOption deploymentOption) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
		{
			_accountService = accountService;
			_mapper = mapper;
			_logger = logger;
			this.cacheService = cacheService;
			this.customerService = customerService;
			this.appsettingService = appsettingService;
			this.decoder = decoder;
		}

		[HttpPost, Route("login")]
		[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
		[AllowAnonymous]
		public async Task<string> Login([FromBody] LoginCommand command, [FromHeader] string dashboardVersion)
		{
			CheckUsingDashboardV2(dashboardVersion, command.UserName);


			await CheckSuperAdminRecord(command.UserName, dashboardVersion);

			return await _accountService.LoginAsync(command.UserName, command.Password);
		}

		[HttpGet, Route("permissionstoken")]
		[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
		public async Task<string> GetPermissionsToken([FromHeader] string dashboardVersion)
		{
			CheckUsingDashboardV2(dashboardVersion, GetCurrentUsername());

			return await _accountService.GetAccessToken(GetCurrentUsername());
		}

		[HttpPost, Route("createAccount")]
		[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]

		public async Task<int> CreateAccount([FromBody] RegisterCommand command)
		{
			//var currentRole = GetCurrentRole();
			var currentUserIdStr = GetCurrentUserId();
			int curentUserId = 1;
			int.TryParse(currentUserIdStr, out curentUserId);

			int Id = await _accountService.CreateAccountAsync(
				command.UserName.Trim(' '),
				command.Password,
				command.Enable,
				command.IsAdmin,
				"",
				command.IsAccessToConfigOperation,
				curentUserId
				);
			_logger.CreateAccount(command.UserName.Trim(' '));
			return Id;
		}

		[HttpPost, Route("changeRole")]
		[ProducesResponseType(StatusCodes.Status200OK)]

		public async Task ChangeRole([FromBody] ChangeRoleCommand command)
		{
			//int.TryParse(command.UserId, out int id);
			//if (await _accountService.IsAccessLoginUserToChangeAnotherUserId(GetCurrentUserId(), id))
			//{
			await _accountService.ChangeAccountRolesAsync(command.UserId, command.Roles);
			_logger.ChangeUserRole(command.UserId);
			_logger.AddedUserRoleInfo(command.Roles, command.UserId);
			//}
		}

		[HttpDelete("{accountId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]

		public async Task Delete([FromRoute] string accountId)
		{
			await _accountService.DeleteAccoutAsync(accountId);
			_logger.DeleteAccount(accountId);

		}

		[HttpPut, Route("resetPassword")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		public async Task ResetPassword([FromBody] ResetPasswordCommand command)
		{
			string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				userId = User.FindFirst("nameid")?.Value;
			await _accountService.ResetPasswordAsync(userId, command.oldPass, command.newPass);
			_logger.ResetPassword(userId);
		}

		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<UserDTO>), StatusCodes.Status200OK)]

		public async Task<IEnumerable<UserDTO>> GetAccounts([FromHeader] string dashboardVersion)
		{
			var currentUserIdStr = GetCurrentUserId();
			int curentUserId = 1;
			int.TryParse(currentUserIdStr, out curentUserId);

			if (dashboardVersion != "2")
			{
				var users = await _accountService.GetAccoutsAsync(curentUserId);
				var appSetting = await appsettingService.GetSuperAdminAppSetting();
				var userNames = decoder.DecodeRaw(appSetting?.FirstOrDefault(x => x.Key == ApiGateway.Core.Business.Constants.SuperAdminKey)?.Value, SuperAdmin.Encryptionkey);
				var currentUser = await GetCurrentUser();
				var isSuperAdmin = userNames.Replace(" ", "").Split(',').Contains(currentUser.UserName);

				if (!isSuperAdmin)
				{
					if (currentUser.IsAdmin)
						users = users.Where(x => !userNames.Contains(x.UserName)).ToList();
					else
						users = users.Where(x => !x.IsAdmin && !userNames.Contains(x.UserName)).ToList();
				}

				return _mapper.Map<IEnumerable<UserDTO>>(users);
			}
			else
			{


				var currentUser = await GetCurrentUser();
				var features = await GetFeatures();
				var users = await _accountService.GetAccoutsAsync(curentUserId);
				if (features.Users.Any(m => m.ToLower() == currentUser.UserName.ToLower()))
					return _mapper.Map<IEnumerable<UserDTO>>(users);
				else
				{
					var excludedUsers = users.Where(m => !features.Users.Contains(m.UserName.ToLower()));
					return _mapper.Map<IEnumerable<UserDTO>>(excludedUsers.Where(m => m.ParentUserId.HasValue));
				}
			}
		}

		[HttpGet, Route("currentAccount")]
		[ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
		public async Task<UserDTO> GetCurrentAccount()
		{
			return await GetCurrentUser();
		}

		private async Task<UserDTO> GetCurrentUser()
		{
			string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				userId = User.FindFirst("nameid")?.Value;
			User user = await _accountService.GetAccoutAsync(userId);
			return _mapper.Map<UserDTO>(user);
		}

		[HttpPut("{accountId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]

		public async Task UpdateAccount([FromBody] UpdateAccountCommand updateAccountCommand, [FromRoute] string accountId)
		{
			User user = await _accountService.UpdateAccoutAsync(
				accountId,
				updateAccountCommand.UserName?.Trim(' '),
				updateAccountCommand.Email?.Trim(' '),
				updateAccountCommand.Mobile?.Trim(' '),
				updateAccountCommand.IsAdmin,
				updateAccountCommand.Password,
				updateAccountCommand.Enable,
				updateAccountCommand.Roles,
				updateAccountCommand.IsAccessToConfigOperation
				);
			_logger.UpdateAccount(accountId);
			_logger.UpdatedAccountInfo(user);
		}

		[HttpPut("BulkUpdateEnabledField")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> BulkUpdateEnabledFieldAsync([FromBody] BulkUpdateEnabledFieldCommand<int> command, CancellationToken cancellationToken)
		{
			return await _accountService.BulkUpdateEnabledFieldAsync(command.Ids, command.Enabled, cancellationToken);
		}

		[HttpPut, Route("currentAccount")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		public async Task UpdateCurrentAccount([FromBody] UpdateCurrentAccountCommand updateAccountCommand)
		{
			string accountId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(accountId))
				accountId = User.FindFirst("nameid")?.Value;

			User user = await _accountService.UpdateAccoutAsync(accountId, updateAccountCommand.UserName, updateAccountCommand.Email, updateAccountCommand.Mobile);
			_logger.UpdateCurrentAccount(accountId);
			_logger.UpdatedCurrentAccountInfo(user);
		}

		[HttpPost, Route("SimpleAccount")]
		[ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
		[AllowAnonymous]
		public async Task<SimpleUserDTO> GetSimpleAccount([FromBody] UserNameCommand command)
		{
			var user = (await _accountService.GetSimpleAccoutAsync(command.UserName));
			if (user != null && user.Enable)
			{
				return new SimpleUserDTO()
				{
					Email = MaskEmail(user.Email),
					PhoneNumber = MaskPhoneNumber(user.PhoneNumber)
				};
			}

			return null;

		}

		private string MaskPhoneNumber(string phoneNumber)
		{
			var result = phoneNumber;
			if (!string.IsNullOrEmpty(phoneNumber))
			{
				var phoneRegex = new Regex(@"(?<=09\d{1})(\d{2})", RegexOptions.Compiled);
				result = phoneRegex.Replace(phoneNumber, "***");
			}
			return result;
		}

		private string MaskEmail(string email)
		{
			string result = email;
			if (!string.IsNullOrEmpty(email) && email.Contains("@"))
			{
				var parts = email.Split('@');
				if (parts.Length == 2)
					result = parts[0].Substring(0, 1) + "***@" + parts[1];
			}

			return result;
		}


		[HttpPost, Route("LoginWithResetCode")]
		[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
		[AllowAnonymous]
		public async Task<string> LoginWithResetCode([FromBody] LoginCommand command, [FromHeader] string dashboardVersion)
		{
			await CheckSuperAdminRecord(command.UserName, dashboardVersion);

			var user = await _accountService.GetSimpleAccoutAsync(command.UserName);
			if (user != null && user.Enable)
			{
				var resetCode = await cacheService.GetUserResetCodeAsync(user.Id);
				var isValid = !string.IsNullOrEmpty(resetCode) && (resetCode == command.Password);

				if (isValid)
				{
					await cacheService.RemoveUserResetCodeAsync(user.Id);
					return await _accountService.GenerateJwtTokenAsync(user, false);
				}
			}

			//return null;
			throw new System.Exception("Not Autorize"); //_exceptionFactory.LoginFailed();

		}

		[HttpPost("SendResetCodeSms")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		[AllowAnonymous]
		public async Task<bool> SendResetCodeSms([FromBody] UserNameCommand command, [FromHeader] string dashboardVersion)
		{
			await CheckSuperAdminRecord(command.UserName, dashboardVersion);
			await customerService.SendResetCodeSms(command.UserName);
			return true;
		}

		private async Task CheckSuperAdminRecord(string userName, string dashboardVersion)
		{
			if (dashboardVersion == "2")
				return;

			var appSetting = await appsettingService.GetSuperAdminAppSetting();
			var userNames = decoder.DecodeRaw(appSetting?.FirstOrDefault(x => x.Key == ApiGateway.Core.Business.Constants.SuperAdminKey)?.Value, SuperAdmin.Encryptionkey);
			var access = decoder.DecodeRaw(appSetting?.FirstOrDefault(x => x.Key == ApiGateway.Core.Business.Constants.SuperAdminKeyAccess)?.Value, SuperAdmin.Encryptionkey);
			var superAdmin = new SuperAdmin(userNames, access, userName);

			if (string.IsNullOrEmpty(userNames) || (!superAdmin.IsSuperAdmin && string.IsNullOrEmpty(access)))
				throw new System.Exception(ApiGateway.Core.Business.Constants.ErrorInSuperAdminRecord);

			_accountService.SetSuperAdmin(userNames, access, userName);
		}

		[HttpPost("SendResetCodeMail")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		[AllowAnonymous]
		public async Task<bool> SendResetCodeMail([FromBody] UserNameCommand command, [FromHeader] string dashboardVersion)
		{
			await CheckSuperAdminRecord(command.UserName, dashboardVersion);
			await customerService.SendResetCodeMail(command.UserName);
			return true;
		}

		[HttpPost("SetPassword")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> SetPassword([FromBody] PasswordCommand command)
		{
			//await _accountService.SetPasswordAsync(command.UserName);
			//logger.AddCustomer(customer.Id);
			//logger.AddedCustomerInfo(customer);
			//return mapper.Map<CustomerDTO>(model);

			string accountId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(accountId))
				accountId = User.FindFirst("nameid")?.Value;

			await _accountService.SetPasswordAsync(accountId, command.Password);

			return true;
		}

		[HttpGet("UserClaims/{userId}")]
		public async Task<List<string>> getUserAccessList(string userId)
		{
			return await _accountService.GetUserClaims(userId);
		}

		[HttpGet("UserRoles/{userId}")]
		public async Task<List<string>> getUserRoles(string userId)
		{
			return await _accountService.GetUserRoles(userId);
		}

		[HttpPost("addclaims")]
		public async Task AddClaims([FromBody] CreateUserClaimCommand createUserClaimCommand)
		{
			//if (await _accountService.IsAccessLoginUserToChangeAnotherUserId(GetCurrentUserId(), createUserClaimCommand.UserId))
			await _accountService.AddClaimesToUser(createUserClaimCommand.UserId, createUserClaimCommand.Claims);
		}

		[HttpPost("setfeatures")]
		public async Task SetFeatures([FromBody] FeatureAndUser feature)
		{
			await _accountService.SetFeatures(feature);
			_logger.LogWarning($"SetFeatures call from api by {GetCurrentUsername()}. data: {feature.ToSafeJson()}");
		}

		[HttpGet("getfeatures")]
		[AllowAnonymous]
		public async Task<FeatureAndUser> GetFeatures()
		{
			return await _accountService.GetFeatures();
		}

		[HttpGet("getavailableaccess")]
		[AllowAnonymous]
		public async Task<List<Permission>> GetAvailableAccess()
		{
			var currentUserIdStr = GetCurrentUserId();
			int curentUserId = 1;
			int.TryParse(currentUserIdStr, out curentUserId);
			return await _accountService.GetAvailableAccess(curentUserId);
			//return Permission.GetAll<Permission>().ToList();
		}

		[HttpGet("GetAvailableClaims")]
		public async Task<List<string>> GetAvailableClaims()
		{
			var claims = await _accountService.GetCalculatedUserClaims(GetCurrentUsername());
			return claims.Select(m => m.Type).ToList();
		}

		[HttpGet("getmenuitems")]
		[AllowAnonymous]
		public async Task<MenuItems> GetSideMenuItems()
		{
			MenuItems menuItems = new MenuItems();

			if (string.IsNullOrWhiteSpace(GetCurrentUsername()))
				return menuItems;

			var claims = await _accountService.GetCalculatedUserClaims(GetCurrentUsername());

			menuItems.IsShowBaseInfo =
		   (claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
		   (claims.Any(m => m.Type == Permission.Mediator.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_RegexRoll.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_Scope.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_Endpoint.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_ResultMessage.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_MsgMapping.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_ClientInfoServiceMapping.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_AppSetting.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_AMQueue.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_Zone.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_Zone.GetAccessKey(AccessMode.View))) ||
		   (claims.Any(m => m.Type == Permission.BaseInfo_BankBin.GetAccessKey(AccessMode.View)));

			menuItems.IsShowBaseInfo_Rule =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.BaseInfo_BusinessRulesPropertyType.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.BaseInfo_BusinessRulesPropertyOperator.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.BaseInfo_BusinessRuleTemplates.GetAccessKey(AccessMode.View)));

			menuItems.IsShowModule =
				(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.Module.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.ModuleApi.GetAccessKey(AccessMode.View)));

			menuItems.IsShowServiceConsumers =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.Clients_Customer.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Clients_Customer.GetAccessKey(AccessMode.View)));

			menuItems.IsShowAccess =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.Subscriptions_SubscriptionsList.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Access_ClientInfoAccess.GetAccessKey(AccessMode.View)));

			menuItems.IsShowCB =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.CircuitBreaker_CurrentCircuitBreakerState.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.CircuitBreaker_CircuitBreakerStateChangeHistory.GetAccessKey(AccessMode.View)));

			menuItems.IsShowUsers =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.User.GetAccessKey(AccessMode.View)));

			menuItems.IsShowDeployment =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.Deployment_VersionManagement.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Deployment_Throttle.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Deployment_Cache.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Deployment_ObjectStorageList.GetAccessKey(AccessMode.View)));

			menuItems.IsShowContradiction =
			(claims.Any(m => m.Type == ClaimTypes.Role && m.Value.ToLower() == "superfullaccess")) ||
			(claims.Any(m => m.Type == Permission.Contradiction_UnknownPaya.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_SuccessfulPaya.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_UnknownSatna.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_SuccessfulSatna.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_UnknownCard.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_SuccessfulCard.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_UnknownIssueDocument.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_UnknownSiagh.GetAccessKey(AccessMode.View))) ||
			(claims.Any(m => m.Type == Permission.Contradiction_UnsuccessfulTransactionsInQueue.GetAccessKey(AccessMode.View)));

			return menuItems;
		}
	}
}