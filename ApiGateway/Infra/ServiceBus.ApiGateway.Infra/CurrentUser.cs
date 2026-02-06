using ServiceBus.ApiGateway.Core.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra
{
    public class CurrentUser : ICurrentUser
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
