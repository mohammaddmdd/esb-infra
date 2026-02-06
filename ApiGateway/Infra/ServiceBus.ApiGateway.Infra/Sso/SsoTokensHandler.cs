using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using ServiceBus.ApiGateway.Core.Business.Sso;
using System.Linq;
using ServiceBus.ApiGateway.Core.Infra.Cache;

namespace ServiceBus.ApiGateway.Infra.Sso;

public class SsoTokensHandler : ISsoTokensHandler
{
    private readonly IBackendCacheService _cacheService;
    private readonly IHttpClientFactory _httpClientFactory;

    public SsoTokensHandler(
        IHttpClientFactory httpClientFactory,
        IBackendCacheService cacheService
        )
    {
        _httpClientFactory = httpClientFactory;
        _cacheService = cacheService;
    }

    public async Task<SsoDto.SsoResponse> GetSsoClientCredentionalsTokenFromOAuthToken(string ssoUrl, string clientId, string clientSecret, string branchCode, string scope, TimeSpan timeout)
    {
        string tokenPattern = $"SsoSysToken-b{branchCode}";
        string lockKey = $"LockSsoSysToken-b{branchCode}";
        bool isRedisLockd = false;
        try
        {
            var cachedToken = await _cacheService.GetKey<string>(tokenPattern);
            if (!string.IsNullOrWhiteSpace(cachedToken))
            {
                StaticLogger.Logger.Information($"get system token from cache for branch: {branchCode}");
                return SsoDto.SsoResponse.Success(cachedToken);
            }

            await _cacheService.GetLock(lockKey);
            isRedisLockd = true;

            cachedToken = await _cacheService.GetKey<string>(tokenPattern);
            if (!string.IsNullOrWhiteSpace(cachedToken))
            {
                StaticLogger.Logger.Information($"get system token from cache after lock for branch: {branchCode}");
                return SsoDto.SsoResponse.Success(cachedToken);
            }

            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();

                var httpClient = _httpClientFactory.GetOrCreate(new Uri(ssoUrl));
                watcher.Start();
                cts.CancelAfter(timeout);

                var body = new Dictionary<string, string>();
                body.Add("grant_type", "client_credentials");
                body.Add("client_id", clientId);
                body.Add("client_secret", clientSecret);
                body.Add("scope", scope);
                body.Add("client_claims", "{\"branch_code\":\"" + branchCode + "\"}");
                var req = new HttpRequestMessage(HttpMethod.Post, $"{ssoUrl.TrimEnd('/')}/oauth/token") { Content = new FormUrlEncodedContent(body) };

                StaticLogger.Logger.Information($"get system token from sso for branch: {branchCode}. request: url:{ssoUrl}, body: {body.ToSafeJson()}, timeout: {timeout.TotalMilliseconds}");

                using (var httpResponse = await httpClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cts.Token))
                {
                    cts.Cancel();
                    watcher.Stop();
                    var result = await httpResponse.Content.ReadAsStringAsync();
                    var token = result.JsonDeserialize<SsoDto.ClientCredentionalResult>();
                    token.StatusCode = httpResponse.StatusCode;

                    StaticLogger.Logger.Information($"get system token from sso for branch: {branchCode}. result: {result}");

                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        await _cacheService.SetAsync(tokenPattern, token.AccessToken, TimeSpan.FromSeconds(token.ExpireIn - 30));
                        StaticLogger.Logger.Information($"cached system token for branch: {branchCode}");

                        return SsoDto.SsoResponse.Success(token.AccessToken);
                    }

                    return SsoDto.SsoResponse.Error(token.Error);
                }
            }
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"exeption from get token for branch: {branchCode}");
            return SsoDto.SsoResponse.Error("exception occurred");
        }
        finally 
        {
            if (isRedisLockd)
                await _cacheService.ReleaseLock(lockKey);
        }
    }

    public bool IsExpiredToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token); ;

            if (jwt.ValidTo < DateTime.Now.AddSeconds(30))
                return false;

            return true;
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"exeption from check IsExpiredToken: {token}");
            return false;
        }
    }

    public string GetBranchCodeFromToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token); ;

            return jwt.Claims.FirstOrDefault(m => m.Type == "branch_code").Value;
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"exeption from GetBranchCodeFromToken: {token}");
            return null;
        }
    }
}
