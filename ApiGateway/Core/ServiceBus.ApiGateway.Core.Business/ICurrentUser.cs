using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business
{
    public interface ICurrentUser
    {
        string GetUserId();
		UserAuditInfo GetTokenInfo();
    }

	public record UserAuditInfo(string UserId, string Username, string FullName = null, string NationalCode = null, string Mobile = null, string TokenIp = null, string TokenId = null, string issueAt = null);
}