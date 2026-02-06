using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Sso;

public interface ISsoTokensHandler
{
    Task<SsoDto.SsoResponse> GetSsoClientCredentionalsTokenFromOAuthToken(string ssoUrl, string clientId, string clientSecret, string branchCode, string scope, TimeSpan timeout);
    bool IsExpiredToken(string token);
    string GetBranchCodeFromToken(string token);
}
