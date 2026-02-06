using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.OAuth.GetToken.Models;
using Mediator.OAuth.GetToken.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Oauth.GetToken.Helpers;

//ESBEX-2390
//ESBEX-3173
namespace Mediator.OAuth.GetToken;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        var lockKey = string.Empty;
        var useCache = false;
        try
        {
            InputRequest inputRequest;
            
            if (dispatcherMessage.StaticValues.TryGetValue("Esb-Sso-IsEsbCall", out var IsEsbCall) && IsEsbCall.ToSafeBool())
            {
                logger.LogDebug("UseClientDataFromOptions");                

                var oAuth_ClientId = CommonHelper.GetConfig(dispatcherMessage, "OAuth_ClientId");
                var oAuth_ClientSecret = CommonHelper.GetConfig(dispatcherMessage, "OAuth_ClientSecret");
                var oAuth_Scope = CommonHelper.GetConfig(dispatcherMessage, "OAuth_Scope");
                var oAuth_GrantType = CommonHelper.GetConfig(dispatcherMessage, "OAuth_GrantType");
                var clientClaims = CommonHelper.GetConfig(dispatcherMessage, "Client_Claims");

                inputRequest = InputRequest.Create(oAuth_ClientId, oAuth_ClientSecret, oAuth_Scope, oAuth_GrantType, !string.IsNullOrWhiteSpace(clientClaims) ? clientClaims.JsonDeserialize<ClientClaim>() : null);
            }
            else
            {
                logger.LogDebug("UseClientDataFromBodyBytes");

                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                inputRequest = body.JsonDeserialize<InputRequest>();
            }

            var hasUseCache = dispatcherMessage.StaticValues.TryGetValue("Esb-Sso-UseCacheToken", out var useStaticCache);

            if (hasUseCache && useStaticCache.ToSafeBool())
            {
                useCache = useStaticCache.ToSafeBool();
                logger.LogDebug("MediatorHasPureServiceCallWithCache");

                lockKey = inputRequest.ClientId + "-OAuthLock";
                var cachekey = inputRequest.ClientId + "-OAuthToken";

                dispatcherMessage.SetExtraValue("OAuthGetToken_LockKey", lockKey);
                dispatcherMessage.SetExtraValue("OAuthGetToken_Cachekey", cachekey);

                var token = await cacheService.GetKey<string>(cachekey);

                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock(lockKey);
                    token = await cacheService.GetKey<string>(cachekey);

                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        FillResponseAndExtravalue(dispatcherMessage, token);
                        await cacheService.ReleaseLock(lockKey);
                    }
                    else
                        FillRequestToSend(dispatcherMessage, inputRequest);
                }
                else
                    FillResponseAndExtravalue(dispatcherMessage, token);
            }
            else
            {
                logger.LogDebug("MediatorHasPureServiceCallWithNoCache");
                FillRequestToSend(dispatcherMessage, inputRequest);
            }
            dispatcherMessage.SetExtraValue("OAuthGetToken_UseCache", useCache);
        }
        catch (MediatorException)
        {
            if (useCache)
                await cacheService.ReleaseLock(lockKey);

            throw;
        }
        catch (Exception ex)
        {
            if (useCache)
                await cacheService.ReleaseLock(lockKey);

            logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
            throw new MediatorException("UnhandeledInflowExc", 0);
        }
    }
    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        Message message;
        var lockKey = dispatcherMessage.GetExtraValue<string>("OAuthGetToken_LockKey");
        var cacheKey = dispatcherMessage.GetExtraValue<string>("OAuthGetToken_Cachekey");
        var useCache = dispatcherMessage.GetExtraValue<bool>("OAuthGetToken_UseCache");

        try
        {
            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
            if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
            {
                message = await requestManager.GetResultMessageByRsCode(1);

                if (useCache)
                {
                    var gapTime = int.Parse(dispatcherMessage.ApiOptions["Esb-SSO-GapTime"]);
                    var tokenExpiresIn = new TimeSpan(0, 0, response.ExpiresIn - gapTime);
                    await cacheService.SetAsync(cacheKey, Result.Create(message, response).ToSafeJson(), tokenExpiresIn);
                }
            }
            else
            {
                message = await requestManager.GetThirdPartyResultMessages("SSOToken", ((int)dispatcherMessage.StatusCode).ToSafeString());
                if (!string.IsNullOrEmpty(response.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;
            }

            dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
            //extravalue is not esb standard response model(In next step should check model has Accesstoken  property!).
            dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.StatusCode = HttpStatusCode.OK;

        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Mediator.Oauth.GetToken failed.", ex);
            throw new MediatorException("UnhandeledOutflowExc", 0);
        }
        finally
        {
            if (useCache)
                cacheService.ReleaseLock(lockKey);
        }
    }

    #region PRIVATE METHODS

    private static void FillRequestToSend(DispatcherMessage dispatcherMessage, InputRequest inputRequestModel)
    {
        var clientClaims = ClientClaimsForSend.Create(inputRequestModel);
        dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequestModel, clientClaims);
        dispatcherMessage.HttpMethod = HttpMethodType.Post;
        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
    }
    private static void FillResponseAndExtravalue(DispatcherMessage dispatcherMessage, string token)
    {
        dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()?.ToUpper()}", token);
        dispatcherMessage.EndPointResponse = token;
        dispatcherMessage.IsPreMediationStep = true;
        dispatcherMessage.ContentType = "application/json";
    }

    #endregion
}
