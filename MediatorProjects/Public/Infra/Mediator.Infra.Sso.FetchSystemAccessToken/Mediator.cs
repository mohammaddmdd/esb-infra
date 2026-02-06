using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Mediator.Infra.Sso.FetchSystemAccessToken;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        string lockKey = "LockSsoSysToken-b{0}";
        bool isRedisLockd = false;
        try
        {
            if (dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out _))
            {
                dispatcherMessage.IsPreMediationStep = true;
                logger.LogInformation($"accessToken exists in headers");
                return;
            }

            if (!dispatcherMessage.OAuth2.HasValue || string.IsNullOrWhiteSpace(dispatcherMessage.OAuth2.Value.Token))
            {
                dispatcherMessage.IsPreMediationStep = true;
                logger.LogInformation($"OAuth-2 token not found");
                return;
            }

            string branchCode = GetBranchCodeFromToken(dispatcherMessage.OAuth2.Value.Token, logger);
            if (string.IsNullOrWhiteSpace(branchCode))
            {
                dispatcherMessage.IsPreMediationStep = true;
                logger.LogInformation($"OAuth-2 token not contains branch_code");
                return;
            }

            dispatcherMessage.SetExtraValue("TokenBranchCode", branchCode);

            string tokenPattern = $"SsoSysToken-b{branchCode}";

            var cachedToken = await cacheService.GetKey<string>(tokenPattern);
            if (!string.IsNullOrWhiteSpace(cachedToken))
            {
                dispatcherMessage.RequestHeaders["accessToken"] = new string[] { cachedToken };
                dispatcherMessage.IsPreMediationStep = true;
                logger.LogInformation($"get system token from cache for branch: {branchCode}");
                return;
            }

            lockKey = string.Format(lockKey, branchCode);

            await cacheService.GetLock(lockKey);
            isRedisLockd = true;

            cachedToken = await cacheService.GetKey<string>(tokenPattern);
            if (!string.IsNullOrWhiteSpace(cachedToken))
            {
                dispatcherMessage.RequestHeaders["accessToken"] = new string[] { cachedToken };
                dispatcherMessage.IsPreMediationStep = true;
                logger.LogInformation($"get system token from cache for branch: {branchCode}");
                await cacheService.ReleaseLock(lockKey);
                return;
            }

            string clientId = dispatcherMessage.ApiOptions["ClientId"];
            string clientSecret = dispatcherMessage.ApiOptions["ClientSecret"];
            string scope = dispatcherMessage.ApiOptions["Scope"];

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret) || string.IsNullOrWhiteSpace(scope))
            {
                dispatcherMessage.IsPreMediationStep = true;
                logger.LogWarning("SSO configs not find in options");
                await cacheService.ReleaseLock(lockKey);
                return;
            }

            dispatcherMessage.UrlEncodeParams.Add(new("grant_type", "client_credentials"));
            dispatcherMessage.UrlEncodeParams.Add(new("client_id", clientId));
            dispatcherMessage.UrlEncodeParams.Add(new("client_secret", clientSecret));
            dispatcherMessage.UrlEncodeParams.Add(new("scope", scope));
            dispatcherMessage.UrlEncodeParams.Add(new("client_claims", "{\"branch_code\":\"" + branchCode + "\"}"));
        }
        catch (Exception ex)
        {
            if (isRedisLockd)
                await cacheService.ReleaseLock(lockKey);
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        string lockKey = "LockSsoSysToken-b{0}";
        try
        {
            lockKey = string.Format(lockKey, dispatcherMessage.GetExtraValue<string>("TokenBranchCode"));

            var token = dispatcherMessage.EndPointResponse.JsonDeserialize<SsoDto.ClientCredentionalResult>();
            token.StatusCode = dispatcherMessage.StatusCode;
            if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
            {
                string branchCode = GetBranchCodeFromToken(token.AccessToken, logger);
                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    logger.LogWarning($"branch code not find in sso token");
                }

                string tokenPattern = $"SsoSysToken-b{branchCode}";

                await cacheService.SetAsync(tokenPattern, token.AccessToken, TimeSpan.FromSeconds(token.ExpireIn - 30));

                dispatcherMessage.RequestHeaders["accessToken"] = new string[] { token.AccessToken };

                logger.LogInformation($"cached system token for branch: {branchCode}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
        finally
        {
            await cacheService.ReleaseLock(lockKey);
        }
    }

    private string GetBranchCodeFromToken(string token, ILogger logger)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token); ;

            return jwt?.Claims?.FirstOrDefault(m => m.Type == "branch_code")?.Value;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "branch_code not find from OAuth-2 token");
            return null;
        }
    }
}
