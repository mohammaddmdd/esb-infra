using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.PodIpg.Ott.Shared;
using Mediator.Ex.PodIpg.Ott.Models;
using Mediator.Ex.PodIpg.Ott.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodIpg.Ott.Interfaces;

namespace Mediator.Ex.PodIpg.Ott
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var lockKey = string.Empty;

            try
            {
                IInputRequest inputRequest;

                if (dispatcherMessage.StaticValues[OttConsts.UseTokenFromConfig].ToSafeBool())
                {
                    string token;
                    dispatcherMessage.ApiOptions.TryGetValue(OttConsts.TokenName, out string tokenName);
                    if (tokenName == null)
                        token = dispatcherMessage.ApiOptions[OttConsts.PodIpgToken];
                    else
                        token = dispatcherMessage.ApiOptions[tokenName];

                    inputRequest = new InPureInputRequest();
                    inputRequest.Token = token;
                }
                else
                    inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var isPureService = dispatcherMessage.MediatorNamespaces.Count == 1;

                var useCache = true;
                dispatcherMessage.ApiOptions.TryGetValue(OttConsts.PodIpgOttUseCache, out string cacheConfig);
                if (cacheConfig != null)
                    useCache = bool.Parse(cacheConfig);

                if (useCache)
                {
                    var redisKey = $"{OttConsts.PodIpgOtt}:{inputRequest.Token}";
                    lockKey = $"{OttConsts.RedisLock}:{inputRequest.Token}";
                    var tokenObj = await cacheService.GetKey<string>(redisKey);
                    if (!string.IsNullOrEmpty(tokenObj))
                        await CheckEndPointResponse(dispatcherMessage, requestManager, tokenObj, OttConsts.PodIpgOtt, isPureService);
                    else
                    {
                        await cacheService.GetLock(lockKey);
                        tokenObj = await cacheService.GetKey<string>(redisKey);
                        if (string.IsNullOrEmpty(tokenObj))
                        {
                            CreateOttRequest(dispatcherMessage, inputRequest);
                        }
                        else
                            await CheckEndPointResponse(dispatcherMessage, requestManager, tokenObj, OttConsts.PodIpgOtt, isPureService);
                    }
                }
                else
                {
                    CreateOttRequest(dispatcherMessage, inputRequest);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(lockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var token = dispatcherMessage.GetExtraValue<string>(OttConsts.PodIpgToken);
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("UnsuccessResponse", (int)RsCodeType.OperationFailedProblem);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response?.HasError == null)
                    throw new MediatorException("NullResponse", (int)RsCodeType.OperationFailedProblem);

                Message message;

                if (!response.HasError.Value)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    dispatcherMessage.SetExtraValue($"{OttConsts.PodIpgOtt}", response.Ott);
                    await cacheService.SetAsync(
                        $"{OttConsts.PodIpgOtt}:{token}",
                        RedisData.Set(response).ToJson(),
                        TimeSpan.FromSeconds(dispatcherMessage.ApiOptions[OttConsts.ExpireTime].ToSafeInt())
                        );
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(OttConsts.SourceName, response.ErrorCode.ToString());
                    dispatcherMessage.FlowState = false;
                }

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response?.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = OttConsts.JsonContentType;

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
                await cacheService.ReleaseLock($"{OttConsts.RedisLock}:{token}");
            }
        }

        #region PRIVATE METHODS

        private void CreateOttRequest(DispatcherMessage dispatcherMessage, IInputRequest inputRequest)
        {
            var data = new Dictionary<string, string>
                            {
                                {OttConsts.TokenIssuer,dispatcherMessage.StaticValues[OttConsts.PodIpgTokenIssuer] },
                                {OttConsts.Token,inputRequest.Token }
                            };
            HeadersHelper.AddHeaders(dispatcherMessage, data);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = OttConsts.TextPlainContentType;
            dispatcherMessage.SetExtraValue(OttConsts.PodIpgToken, inputRequest.Token);
        }

        private async Task CheckEndPointResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string tokenObj, string podIpgOtt, bool isPourService)
        {
            if (isPourService)
                await CalculateEndpointResponse(requestManager, dispatcherMessage, tokenObj);
            else
                CalculateExtraData(dispatcherMessage, tokenObj, podIpgOtt);
        }

        private void CalculateExtraData(DispatcherMessage dispatcherMessage, string tokenObj, string podIpgOttKey)
        {
            var tokenObject = tokenObj.JsonDeserialize<RedisData>();
            dispatcherMessage.SetExtraValue(podIpgOttKey, tokenObject.Ott);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private async Task CalculateEndpointResponse(IRequestManager requestManager, DispatcherMessage dispatcherMessage, string tokenObj)
        {
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
            var tokenObject = tokenObj.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Create(message, tokenObject).ToJson();
            dispatcherMessage.FlowState = false;
        }
        //public static bool ToBool(this string obj)
        //{

        //    if (!obj.Equals("true", StringComparison.CurrentCultureIgnoreCase) && !obj.Equals("false", StringComparison.CurrentCultureIgnoreCase))
        //        throw Exception();
        //    return bool.TryParse(obj.ToSafeString(), out bool res);
        //}
        #endregion
    }
}
