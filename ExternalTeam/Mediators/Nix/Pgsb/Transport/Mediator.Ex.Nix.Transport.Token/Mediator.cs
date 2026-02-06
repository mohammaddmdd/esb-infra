using System.Net;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Nix.Transport.Token.Shares;
using Mediator.Ex.Nix.Transport.Token.Models;
using Mediator.Ex.Nix.Transport.Token.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Nix.Transport.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Nix.Transport.Token.Helpers.HeaderHelper;

//ESBEX-3284
namespace Mediator.Ex.Nix.Transport.Token;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        var redisKeyName = MediatorConst.TransportToken;
        var useCache = false;

        try
        {
            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.RedisKey, out var extraKey))
                redisKeyName += extraKey;
            dispatcherMessage.SetExtraValue(MediatorConst.RedisKey, redisKeyName);

            if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                useCache = hasUseCache.ToSafeBool();

            if (useCache)
            {
                var token = await cacheService.GetKey<string>(redisKeyName);
                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock(redisKeyName);
                    token = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        CalculateHeader(dispatcherMessage);
                        SendRequest(dispatcherMessage);
                    }
                    else
                    {
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                        await cacheService.ReleaseLock(redisKeyName);
                    }
                }
                else
                    SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
            }
            else
            {
                CalculateHeader(dispatcherMessage);
                SendRequest(dispatcherMessage);
            }
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            if (useCache)
                await cacheService.ReleaseLock(redisKeyName);
            logger.MediatorInFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        string redisKeyName = string.Empty;
        bool useCache = false;

        try
        {
            if (dispatcherMessage.StatusCode != HttpStatusCode.OK)
                throw new MediatorException("NixTransportTokenStatusNotOk", (int)RsCodeType.InvalidServerResponse);

            redisKeyName = dispatcherMessage.GetExtraValue<string>(MediatorConst.RedisKey);

            if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                useCache = hasUseCache.ToSafeBool();

            if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                throw new MediatorException("NixTransportTokenResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
            if (string.IsNullOrWhiteSpace(response?.AccessToken))
                throw new MediatorException("NixTransportTokenResponseIsNull", (int)RsCodeType.InvalidServerResponse);

            if (useCache)
            {
                TimeSpan? tokenExpiresIn = null;                
                var expireTime = response.ExpiresIn != null && response.ExpiresIn != 0 ? response.ExpiresIn.ToSafeInt() : CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.ExpireTime).ToSafeInt();
                if (expireTime > 0)
                    tokenExpiresIn = TimeSpan.FromSeconds(expireTime);

                var redisData = RedisData.Set(response);
                await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), tokenExpiresIn);
            }

            var result = Result.Set(await requestManager.GetResultMessageByRsCode(1), response);

            dispatcherMessage.SetExtraValue(MediatorConst.TransportToken, $"{MediatorConst.Bearer} {response.AccessToken}");
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
        }
        finally
        {
            if (useCache)
                await cacheService.ReleaseLock(redisKeyName);
        }
    }

    #region PrivateMethod

    private static void CalculateHeader(DispatcherMessage dispatcherMessage)
    {
        var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.ClientId]}:{dispatcherMessage.ApiOptions[MediatorConst.ClientSecret]}";
        string authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
        var headersKeyValues = new Dictionary<string, string>
        {
            { MediatorConst.AuthorizationKey, authBasic},
            { MediatorConst.ContentType ,MediatorConst.UrlEncoded}
        };
        HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
    }

    private static void SendRequest(DispatcherMessage dispatcherMessage)
    {
        var outputRequest = OutputRequest.Create(
            CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.UsernameValue),
            CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.PasswordValue),
            CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.GrantTypeValue));

        dispatcherMessage.UrlEncodeParams = outputRequest;
        dispatcherMessage.HttpMethod = HttpMethodType.Post;
        dispatcherMessage.ContentType = MediatorConst.UrlEncoded;
    }

    private static void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
    {
        var cacheData = response.JsonDeserialize<RedisData>();
        dispatcherMessage.EndPointResponse = Result.Set(message, cacheData).ToSafeJson();
        dispatcherMessage.SetExtraValue(MediatorConst.TransportToken, $"{MediatorConst.Bearer} {cacheData.AccessToken}");
        dispatcherMessage.IsPreMediationStep = true;
        dispatcherMessage.ContentType = MediatorConst.JsonContentType;
    }
    #endregion
}