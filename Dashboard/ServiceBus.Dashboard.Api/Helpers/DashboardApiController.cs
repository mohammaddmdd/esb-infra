using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Core.Business.Services;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;

namespace ServiceBus.Dashboard.Api.Helpers
{
	public abstract class DashboardApiController : ControllerBase
	{
		private readonly ILogger<DashboardApiController> logger;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IRoleService _roleService;
		private readonly ICurrentUser currentUser;
		private readonly DeploymentOption _deploymentOption;

		public DashboardApiController(
			ILogger<DashboardApiController> logger,
			IHttpContextAccessor httpContextAccessor,
			IRoleService roleService,
			ICurrentUser currentUser,
			DeploymentOption deploymentOption)
		{
			this.logger = logger;
			this._httpContextAccessor = httpContextAccessor;
			this._roleService = roleService;
			this.currentUser = currentUser;
			this._deploymentOption = deploymentOption;
		}
		protected void CheckDeploymentAccess(string dashboardVersion)
		{
			if (dashboardVersion == "2")
				return;

			var username = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);
			var Actions = _roleService.GetUserAccessList(username, out bool isAdmin, out bool isSuperAdmin);
			if (!_deploymentOption.UseDeployment || !_deploymentOption.DeploymentAccessUsers.Any(m => m == username) || !(isAdmin))
				throw new Exception($"دسترسی جهت فراخوانی این سرویس وجود ندارد");
		}

		protected void CheckUsingDashboardV2(string dashboardVersion, string username = null)
		{
			if (username == null) username = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);
			if (dashboardVersion != "2" && !_deploymentOption.OldDashboardAccessUsers.Any(m => m.Trim() == username.Trim()))
				throw new Exception("لطفا از داشبورد نسخه جدید استفاده نمایید :)");
		}

		protected string GetCurrentUsername()
		{
			try
			{
				if (isSsoToken())
					return getSsoData().Username;
				return getLocalData().Username;
			}
			catch (Exception ex)
			{
				logger.LogWarning(ex, "error occurred during getting current Username");
				return "";
			}
		}

		protected string GetCurrentUserId()
		{
			try
			{
				if (isSsoToken())
					return getSsoData().UserId;
				return getLocalData().UserId;
			}
			catch (Exception ex)
			{
				logger.LogWarning(ex, "error occurred during getting current UserId");
				return "0";
			}
		}

		private bool isSsoToken()
		{
			return _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(m => m.Type == "user_info")?.Value == null ? false : true;
		}

		private UserAuditInfo getSsoData()
		{
			string username;
			string tokenIp = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(m => m.Type == "ip")?.Value;
			string tokenId = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(m => m.Type == "jti")?.Value;
			string tokenIssueAt = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(m => m.Type == "iat")?.Value;

			var userInfoClaim = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "user_info");
			if (userInfoClaim != null)
			{
				var json = userInfoClaim.Value;
				using var doc = JsonDocument.Parse(json);
				var root = doc.RootElement;

				username = root.GetProperty("username").GetString();
				string uid = root.GetProperty("uid").GetString();
				string fullname = root.GetProperty("full_name").GetString();
				string nationalCode = root.GetProperty("nin").GetString();
				string mobile = root.GetProperty("mobile").GetString();
				return new(uid, username, fullname, nationalCode, mobile, tokenIp, tokenId, tokenIssueAt);
			}

			username = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(m => m.Type == ClaimTypes.NameIdentifier)?.Value;
			return new(null, username);
		}

		private UserAuditInfo getLocalData()
		{
			var userId = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(m => m.Type == ClaimTypes.NameIdentifier)?.Value;
			var username = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);

			return new(userId, username);
		}
	}
}
