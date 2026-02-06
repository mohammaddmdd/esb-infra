using ServiceBus.ApiGateway.Core.Business;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF
{
	internal class NoOpCurrentUser : ICurrentUser
	{
		public string GetUserId()
		{
			return "0";
		}
		public UserAuditInfo GetTokenInfo()
		{
			return new UserAuditInfo("0", null);
		}
	}
}
