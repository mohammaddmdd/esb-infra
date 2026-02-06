using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.PodIpg.AccessTokenByRefreshToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.UrlEncodeParams = OutputRequest.Set(inputRequest,
                                                            dispatcherMessage.StaticValues["PodIpgProductId"],
                                                            dispatcherMessage.StaticValues["PodIpgGrantType"],
                                                            dispatcherMessage.ApiOptions["PodIpgClientId"],
                                                            dispatcherMessage.ApiOptions["PodIPgClientSecret"]);

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions["PodIpgToken"] },
                    { "_token_issuer_", dispatcherMessage.StaticValues["PodIpgTokenIssuer"] }
                };

                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", 0);

                var message = dispatcherMessage.IsSuccessStatusCode
                                ? await requestManager.GetResultMessageByRsCode(1)
                                : await requestManager.GetThirdPartyResultMessages("PodIpg", response.Error);

                if (message.RsCode == 0 && !string.IsNullOrEmpty(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Set(message, message.RsCode == 1 ? response : null).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
