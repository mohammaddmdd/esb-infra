using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.Dashboard.Infra.UserManagement;
using System.Security.Claims;
using System.Text.Json;

namespace ServiceBus.Dashboard.Api;

/// <summary>
/// This service is created to remove dependency on UserManager (like what CurrentUser service does)
/// So that it can be injected in BaseUserManagementContext because this UserManager already relies on dbcontext
/// </summary>
public class CurrentUserId : ICurrentUserId
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<CurrentUserId> _logger;

    public CurrentUserId(IHttpContextAccessor httpContextAccessor, ILogger<CurrentUserId> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }
    public string GetId()
    {
		try
		{
			if (isSsoToken())
				return getSsoData().UserId;
			return getLocalData().UserId;
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, "error occurred during getting current user id");
			return "0";
		}
	}

	public UserAuditInfo GetTokenInfo()
	{
		try
		{
			if (isSsoToken())
				return getSsoData();
			return getLocalData();
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, $"error occurred during getting current user id");
			return new UserAuditInfo("0", null);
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
