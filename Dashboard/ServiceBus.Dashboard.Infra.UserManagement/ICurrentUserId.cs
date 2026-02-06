using ServiceBus.ApiGateway.Core.Business;

namespace ServiceBus.Dashboard.Infra.UserManagement;

public interface ICurrentUserId
{
    string GetId();
	UserAuditInfo GetTokenInfo();

}