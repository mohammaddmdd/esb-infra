using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Sso;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.ApplicationService.Temp.Helpers;

public static class StaticSsoHandler
{
    static ISsoTokensHandler _ssoTokensHandler;
    static SsoConfigurationDto _ssoConfigurationDto;
    public static void Init(ISsoTokensHandler ssoTokensHandler, SsoConfigurationDto ssoConfigurationDto)
    {
        _ssoTokensHandler = ssoTokensHandler;
        _ssoConfigurationDto = ssoConfigurationDto;
    }

    public static bool IsExpired(string token)
    {
        return _ssoTokensHandler.IsExpiredToken(token);
    }

    public static Task<SsoDto.SsoResponse> GenerateNewTokenByOldToken(string oldToken)
    {
        string branchCode = _ssoTokensHandler.GetBranchCodeFromToken(oldToken);
        if (string.IsNullOrWhiteSpace(branchCode))
        {
            StaticLogger.Logger.Information($"StaticSsoHandler.GenerateNewTokenByOldToken branchCode not found");
            return Task.FromResult(SsoDto.SsoResponse.Success(oldToken));
        }

        StaticLogger.Logger.Information($"StaticSsoHandler.GenerateNewTokenByOldToken branchCode: {branchCode}");
        return _ssoTokensHandler.GetSsoClientCredentionalsTokenFromOAuthToken(_ssoConfigurationDto.SsoUrl, _ssoConfigurationDto.ClientId, _ssoConfigurationDto.ClientSecret, branchCode, _ssoConfigurationDto.Scope, TimeSpan.FromMilliseconds(_ssoConfigurationDto.Timeout));
    }
}
